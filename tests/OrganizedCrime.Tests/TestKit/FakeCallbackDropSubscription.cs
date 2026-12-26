using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

internal sealed class FakeCallbackDropSubscription : IRelease1SmallCourtesyDropSubscription
{
    private readonly Action _dispose;
    private bool _disposed;
    public FakeCallbackDropSubscription(string deadDropGuid, Action dispose) { DeadDropGuid = deadDropGuid; _dispose = dispose; }
    public string DeadDropGuid { get; }
    public void Dispose() { if (_disposed) return; _disposed = true; _dispose(); }
}
