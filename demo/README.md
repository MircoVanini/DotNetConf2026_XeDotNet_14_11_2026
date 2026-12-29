# Performance Improvements in .NET 11: benchmarks, charts and slides

A companion repository for the XeDotNet talk **"Performance Improvements"**, based on Stephen Toub's
[Performance Improvements in .NET 11](https://devblogs.microsoft.com/dotnet/performance-improvements-in-net-11/).

It contains:

- a **.NET 11 solution** with BenchmarkDotNet suites that rebuild the article's main examples. Each benchmark runs on
  **.NET 10 and .NET 11 side by side**, from the same binary and on the same machine;
- a separate suite for **Runtime Async** (`runtime-async=on`) that compares classic and runtime-generated async on .NET 11;
- **raw and normalized results** (BenchmarkDotNet CSV/JSON/Markdown, plus `summary.{json,csv,md}`);
- **charts and runtime diagrams** generated with matplotlib;
- the **slide deck** (35 slides with speaker notes) and a **Markdown companion** with notes, detailed
  explanations, code and the interpretation of every chart, in **Italian** and **English**:

| | Italian | English |
|---|---|---|
| Slides | [`presentation/DotNet11-PerformanceImprovements.pptx`](presentation/DotNet11-PerformanceImprovements.pptx) | [`presentation/DotNet11-PerformanceImprovements.en.pptx`](presentation/DotNet11-PerformanceImprovements.en.pptx) |
| Notes & explanations | [`docs/Presentation-Notes.md`](docs/Presentation-Notes.md) | [`docs/Presentation-Notes.en.md`](docs/Presentation-Notes.en.md) |
| Charts & diagrams | [`docs/images/`](docs/images) | [`docs/images/en/`](docs/images/en) |

## Headline results (Apple M4 Pro, Arm64, .NET 10.0.14 → .NET 11 RC3)

| Area | Benchmark | .NET 10 | .NET 11 | Speedup | Article (x64) |
|---|---|---:|---:|---:|---:|
| Collections | `AsyncEnumerable.Append` ×1000 | 6.03 ms | 19.8 µs | **304×** | 290× |
| Regex | `IgnoreCase` alternation | 292 µs | 5.03 µs | **58×** | 59× |
| Regex | alternation, match | 347 µs | 7.22 µs | **48×** | 91× |
| BigInteger | `ToString`, 100K digits | 114 ms | 5.99 ms | **19×** | 17× |
| Collections | `HashSet.UnionWith` (fresh) | 30.9 µs | 2.90 µs | **10.7×** | 20× |
| Crypto | AES Key Wrap (encrypt) | 546 µs | 63.0 µs | **8.7×** | 22× |
| GC | gen0 GC, 1M `ConditionalWeakTable` entries | 9.99 ms | 1.28 ms | **7.8×** | 34× |
| JIT | Generic virtual method devirtualization | 5.10 ns | 0.67 ns | **7.6×** | 4.0× |
| Runtime Async | completed `await` chain | 24.2 ns | 4.74 ns | **5.1×** | 3.5× |
| Runtime Async | exception through 30 yielding frames | 50.8 µs | 4.80 µs | **10.6×** | 5× |

- 44 cross-runtime comparisons, with a **3.82×** geometric-mean speedup; 40 are faster, 1 is neutral and 3 are slower.
- The regressions on Arm64 are `ToUpperInvariant` (0.81× / 0.73×) and `BigInteger.ShiftLeft` with 64 limbs (0.79×).
- Full tables: [`results/summary.md`](results/summary.md).
- Article-vs-measured analysis: [`docs/Presentation-Notes.md`](docs/Presentation-Notes.md).

![Top speedups](docs/images/chart-top15-speedup.png)

## Repository layout

```
DotNet11PerformanceImprovements.slnx
Directory.Build.props / Directory.Packages.props   # shared settings, central package management
src/
  Net11Perf.Benchmarks/      # net10.0;net11.0. One config with two runtime jobs (RuntimeComparisonConfig)
    Jit/ Gc/ Numerics/ Text/ Globalization/ RegularExpressions/ Collections/
    IO/ Json/ Networking/ Diagnostics/ Cryptography/ Infrastructure/
  Net11Perf.RuntimeAsync/    # net11.0 with runtime-async=on; [RuntimeAsyncMethodGeneration(false)] = classic baseline
results/
  runtime-comparison/results/   # BenchmarkDotNet joined reports (.NET 10 vs .NET 11)
  runtime-async/results/        # BenchmarkDotNet joined reports (classic vs runtime async)
  summary.json / .csv / .md     # normalized data used by charts and slides
docs/
  images/                       # charts (chart-*.png) and runtime diagrams (diagram-*.png), Italian labels
  images/en/                    # same charts and diagrams with English labels
  Presentation-Notes.md         # speaker notes + detailed explanation of every slide (Italian)
  Presentation-Notes.en.md      # same, English
presentation/
  DotNet11-PerformanceImprovements.pptx / .pdf   # Italian deck
  DotNet11-PerformanceImprovements.en.pptx       # English deck
tools/
  generate_charts.py            # BDN reports -> summary.* + charts
  diagrams.py                   # runtime diagrams
  build_presentation.py         # deck + Presentation-Notes.md (deck.py, slides_*.py, pptx_kit.py)
  slides_*_en.py, i18n.py       # English slide content and chart/diagram translations
```

## Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0) (RC3 or later) **and** the .NET 10 runtime. The
  comparison job launches a separate process for each runtime.
- Python 3.10+ for charts and slides: `pip install -r tools/requirements.txt`.

## Running the benchmarks

```bash
dotnet build -c Release

# .NET 10 vs .NET 11, all suites (~25 min with the default short job)
dotnet run -c Release --project src/Net11Perf.Benchmarks -f net11.0 -- --filter '*'

# a single area
dotnet run -c Release --project src/Net11Perf.Benchmarks -f net11.0 -- --filter '*Regex*'

# Runtime Async: classic vs runtime-generated async (.NET 11 only)
dotnet run -c Release --project src/Net11Perf.RuntimeAsync -- --filter '*'
```

The default job uses 1 launch, 4 warmup iterations, 12 measured iterations of 250 ms each, and Server GC, so the whole run
fits in a meetup preparation slot. Set `NET11PERF_FULL=1` to use BenchmarkDotNet's default, more rigorous settings.
`MemoryDiagnoser` and the JSON exporter are always enabled.

## Regenerating charts, slides and notes

```bash
# copy the new BenchmarkDotNet joined reports into results/*/results/, then:
python3 tools/generate_charts.py      # summary.{json,csv,md} + docs/images/chart-*.png
python3 tools/diagrams.py             # docs/images/diagram-*.png
python3 tools/build_presentation.py --template /path/to/Template_16-9.potx

# English version (charts/diagrams in docs/images/en, *.en.pptx, Presentation-Notes.en.md)
python3 tools/generate_charts.py --lang en
python3 tools/diagrams.py --lang en
python3 tools/build_presentation.py --lang en --template /path/to/Template_16-9.potx
```

`build_presentation.py` reads every number from `results/summary.json`, so the slides, tables, notes and
`docs/Presentation-Notes.md` always stay consistent with the measured data. Set `XEDOTNET_TEMPLATE` or pass
`--template` to choose the PowerPoint template.

## Notes on methodology

- The comparison uses **the same benchmark code** on both runtimes; only the runtime changes (and, for
  `TensorPrimitives`, the matching `System.Numerics.Tensors` package version).
- The article's numbers come from x64 (AVX-512) machines, while these results come from Arm64 (NEON, 128-bit vectors).
  - Algorithmic improvements match closely.
  - Vector-width-dependent improvements are smaller on Arm64.
  - A few platform-specific paths regress.
- The results come from a release candidate (11.0 RC3), and numbers may change in the GA release.

## License

[MIT](LICENSE). Benchmark scenarios are adapted from the examples in the .NET blog post; all credit for the underlying
runtime work goes to the .NET team and contributors.
