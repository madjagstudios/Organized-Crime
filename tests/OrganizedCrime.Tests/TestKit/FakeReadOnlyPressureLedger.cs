using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeReadOnlyPressureLedger
{
    public LocalPressureState? State { get; set; }
    public Guid SessionEpoch { get; set; }
    public long LoadEpoch { get; set; }

    public LocalPressureState? Read(string playerId) => State;

    public LocalPressureEvidenceWriteResult Wipe(string playerId) =>
        new(true, LocalPressureEvidenceWriteRejectReason.None, null, "wiped");

    public bool Epochs(out Guid sessionEpoch, out long loadEpoch)
    {
        sessionEpoch = SessionEpoch;
        loadEpoch = LoadEpoch;
        return true;
    }
}
