using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeWipingPressureLedger
{
    public LocalPressureState? State { get; set; }
    public int WipeCalls { get; private set; }
    public LocalPressureEvidenceWriteResult WipeResult { get; set; } = new(true, LocalPressureEvidenceWriteRejectReason.None, null, "wiped");
    public Guid SessionEpoch { get; set; }
    public long LoadEpoch { get; set; }

    public LocalPressureState? Read(string playerId) => State;

    /// <summary>Mirrors LocalPressureTransitions.ApplyRecordWipe: Local Heat to zero, Known Offender false.</summary>
    public LocalPressureEvidenceWriteResult Wipe(string playerId)
    {
        WipeCalls++;
        if (WipeResult.Accepted && State is not null)
            State = new LocalPressureState(
                0, false, State.LastEvidenceGameTime, State.QuietGraceUntil, State.LastDecayEvaluation,
                State.PlayerId, State.Region, State.PropertyCode, State.Revision + 1);
        return WipeResult;
    }

    public bool Epochs(out Guid sessionEpoch, out long loadEpoch)
    {
        sessionEpoch = SessionEpoch;
        loadEpoch = LoadEpoch;
        return true;
    }
}
