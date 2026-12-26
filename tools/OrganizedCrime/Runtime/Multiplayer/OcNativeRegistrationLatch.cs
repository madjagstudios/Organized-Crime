namespace OrganizedCrime.Runtime.Multiplayer;

// A native injector can publish a type before its vtable is complete, so the type may only be
// constructed after registration returns. A call made while registration is running is refused. If
// registration throws, every later attempt is refused until the game restarts.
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
