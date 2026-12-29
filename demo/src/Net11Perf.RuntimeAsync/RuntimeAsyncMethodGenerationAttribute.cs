namespace System.Runtime.CompilerServices;

/// <summary>
/// Experimental, compiler-recognized attribute (matched by name and signature, not shipped as public API).
/// <c>[RuntimeAsyncMethodGeneration(false)]</c> forces the classic compiler-generated state machine for a method
/// even when the assembly is compiled with <c>runtime-async=on</c>, so both lowerings can run side by side.
/// </summary>
[AttributeUsage(AttributeTargets.Method)]
internal sealed class RuntimeAsyncMethodGenerationAttribute(bool runtimeAsync) : Attribute
{
    public bool RuntimeAsync => runtimeAsync;
}
