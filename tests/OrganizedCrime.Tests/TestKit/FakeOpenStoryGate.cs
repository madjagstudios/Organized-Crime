using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;

namespace OrganizedCrime.Tests.TestKit;

internal sealed class FakeOpenStoryGate : IChapter3StoryGate
{
    public bool IsEnvelopeSatisfied() => true;
}
