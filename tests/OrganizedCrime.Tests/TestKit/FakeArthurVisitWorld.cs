using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeArthurVisitWorld : IChapter3ArthurWorld
{
    public bool HasAuthority = true;
    public bool Present = true;
    public bool Spawned = true;
    public bool Moving = true;
    public float Distance = 20f;
    public float Health = 100f;
    public bool InView = true;
    public Chapter3ArthurMutationStatus ComeStatus = Chapter3ArthurMutationStatus.Succeeded;
    public List<string> Mutations { get; } = new();
    public List<string> SaidTexts { get; } = new();

    bool IChapter3ArthurWorld.HasAuthority => HasAuthority;

    public bool PollArthurImpact() => false;

    public Chapter3ArthurReadStatus TryReadArthur(out Chapter3ArthurSnapshot snapshot)
    {
        snapshot = new Chapter3ArthurSnapshot(
            Present, Spawned, true, Moving, true, (0f, 0f, 0f), Distance, 1, Health, InView);
        return Chapter3ArthurReadStatus.Ready;
    }

    public Chapter3ArthurMutationStatus TryMoveOutOfSight(out string reason)
    {
        Mutations.Add("move");
        reason = "moved out of sight";
        return Chapter3ArthurMutationStatus.Succeeded;
    }

    public Chapter3ArthurMutationStatus TryParkArthur(out string reason)
    {
        Mutations.Add("park");
        reason = "parked";
        return Chapter3ArthurMutationStatus.Succeeded;
    }

    public Chapter3ArthurMutationStatus TryVerifyAppearancePaths(out string reason)
    {
        Mutations.Add("verify");
        reason = "paths verified";
        return Chapter3ArthurMutationStatus.Succeeded;
    }

    public Chapter3ArthurMutationStatus TryComeArthur(out string reason)
    {
        Mutations.Add("come");
        reason = ComeStatus == Chapter3ArthurMutationStatus.Succeeded ? "coming" : "the come failed.";
        return ComeStatus;
    }

    public Chapter3ArthurMutationStatus TrySayArthur(string text, out string reason)
    {
        Mutations.Add($"say:{text}");
        SaidTexts.Add(text);
        reason = "said";
        return Chapter3ArthurMutationStatus.Succeeded;
    }

    public Chapter3ArthurMutationStatus TryLeaveArthur(out string reason)
    {
        Mutations.Add("leave");
        reason = "leaving";
        return Chapter3ArthurMutationStatus.Succeeded;
    }

    public Chapter3ArthurMutationStatus TryFacePlayer(out string reason)
    {
        Mutations.Add("face");
        reason = "faced";
        return Chapter3ArthurMutationStatus.Succeeded;
    }

    public Chapter3ArthurMutationStatus TryFacePlayerAtHq(out string reason)
    {
        Mutations.Add("facehq");
        reason = "faced directly";
        return Chapter3ArthurMutationStatus.Succeeded;
    }

    public Chapter3ArthurMutationStatus TryCaptureHqSpot(out (float X, float Y, float Z) local, out float yawDegrees, out string reason)
    {
        Mutations.Add("capture");
        local = (0f, 0f, 0f);
        yawDegrees = 0f;
        reason = "captured";
        return Chapter3ArthurMutationStatus.Succeeded;
    }

    public Chapter3ArthurMutationStatus TryPlaceAtHq(out string reason)
    {
        Mutations.Add("place");
        reason = "placed at the HQ spot";
        return Chapter3ArthurMutationStatus.Succeeded;
    }

    public Chapter3ArthurMutationStatus TryResumeWalk(out string reason)
    {
        Mutations.Add("resume");
        reason = "re-issued";
        return Chapter3ArthurMutationStatus.Succeeded;
    }

    public Chapter3ArthurMutationStatus TryDedupeArthur(out string reason)
    {
        Mutations.Add("dedupe");
        reason = "deduped";
        return Chapter3ArthurMutationStatus.Succeeded;
    }

    public Chapter3ArthurMutationStatus TryPlayAnimationTrigger(string trigger, out string reason)
    {
        Mutations.Add($"anim:{trigger}");
        reason = $"played {trigger}.";
        return Chapter3ArthurMutationStatus.Succeeded;
    }
}
