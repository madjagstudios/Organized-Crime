using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;
using OrganizedCrime.PhoneCallProof;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: original behavior characterized before extraction. See worknote mapping.
internal sealed class FakeArthurPhone : IChapter3ArthurPhone
{
    public sealed record Call(Chapter3ArthurVisitKind Kind, IReadOnlyList<string> Stages, int ChapterDay);

    public bool Succeed = true;
    public List<Call> Calls { get; } = new();

    public bool TryCall(Chapter3ArthurVisitKind kind, IReadOnlyList<string> stages, int chapterDay, out string reason)
    {
        reason = Succeed ? "called" : "the phone failed.";
        if (Succeed)
            Calls.Add(new Call(kind, stages.ToArray(), chapterDay));
        return Succeed;
    }
}
