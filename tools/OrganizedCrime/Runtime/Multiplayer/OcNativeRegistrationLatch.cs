namespace OrganizedCrime.Runtime.Multiplayer;

// A native injector can publish a type before its vtable is complete. Only our
// successful return licenses construction. Failure/re-entry poisons this attempt
// for the process lifetime; there is deliberately no reset on scene changes.
internal sealed class OcNativeRegistrationLatch
{
    private bool _attempted;
    private bool _complete;
    internal void Ensure(Action register)
    {
        if (_complete) return;
        if (_attempted) throw new InvalidOperationException("Native registration is incomplete; restart the process.");
        _attempted = true;
        register();
        _complete = true;
    }
    internal void RequireComplete()
    {
        if (!_complete) throw new InvalidOperationException("Native registration has not completed.");
    }
}
