using OrganizedCrime.Core.Hosting;

namespace OrganizedCrime.Tests.TestKit;

// Explicitly configured by the test; defaults to a non-host session.
internal sealed class FakeHostGate : IHostGate
{
    public bool IsHost { get; set; }
}
