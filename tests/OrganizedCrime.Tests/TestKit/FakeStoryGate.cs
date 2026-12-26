using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

// OC-157: preserves the characterized gate variant; see OC-157-steps.md.
internal sealed class FakeStoryGate : IChapter3StoryGate
{
    public bool Satisfied { get; set; }
    public bool IsEnvelopeSatisfied() => Satisfied;
}
