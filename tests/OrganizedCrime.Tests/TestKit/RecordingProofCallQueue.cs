using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class RecordingProofCallQueue : IPhoneCallQueue
{
    public bool IsAvailable { get; set; } = true;
    public List<PhoneCallProofRequest> Requests { get; } = new();

    public bool TryQueue(PhoneCallProofRequest request)
    {
        if (!IsAvailable)
            return false;

        Requests.Add(request);
        return true;
    }
}
