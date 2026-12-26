using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeCountingPhoneQueue : IRelease1PhoneCallQueue
{
    public int Invocations { get; private set; }
    public bool IsAvailable(Release1PhoneCallRequest request) => true;
    public void Invoke(Release1PhoneCallRequest request) => Invocations++;
}
