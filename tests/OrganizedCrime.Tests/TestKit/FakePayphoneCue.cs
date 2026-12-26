using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakePayphoneCue : IRelease1PayphoneCue
{
    public bool TryShow(string correlationId) => true;
    public void End(string correlationId) { }
    public void Reconcile(string correlationId) { }
    public void Dispose() { }
}
