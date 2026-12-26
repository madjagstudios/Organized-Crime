using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

internal sealed class FakeStoryGate : IChapter3StoryGate
{
    public bool Satisfied { get; set; }
    public bool IsEnvelopeSatisfied() => Satisfied;
}
