using OrganizedCrime.Runtime;
using OrganizedCrime.Model;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class MultiplayerQaStatusTests
{
    [Theory]
    [InlineData(true, true, "ListenHost")]
    [InlineData(true, false, "ServerOnlyUnsupported")]
    [InlineData(false, true, "Client")]
    [InlineData(false, false, "OfflineOrStarting")]
    [InlineData(null, true, "UNKNOWN")]
    [InlineData(true, null, "UNKNOWN")]
    public void Roles_preserve_unknown_and_require_both_started_for_listen_host(bool? server, bool? client, string expected)
    {
        Assert.Equal(expected, MultiplayerQaStatus.PeerRole(server, client));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, true)]
    public void Disabled_or_invalid_command_never_reads_runtime(bool enabled, bool invalid)
    {
        var reads = 0;
        var lines = MultiplayerQaStatus.Execute(invalid ? new[] { "load" } : Array.Empty<string>(), enabled,
            () => { reads++; throw new Exception("must not read"); });
        Assert.Equal(0, reads);
        Assert.Single(lines);
    }

    [Fact]
    public void Unknown_player_count_is_distinct_from_zero()
    {
        Assert.Contains("players=UNKNOWN", MultiplayerQaStatus.FormatPeer(null, false, null));
        Assert.Contains("players=0", MultiplayerQaStatus.FormatPeer(false, false, 0));
    }

    [Fact]
    public void One_failed_read_does_not_discard_other_statuses_or_leak_exception_details()
    {
        var readOrder = new List<int>();
        var lines = MultiplayerQaStatus.ReadStatuses(new[]
        {
            new MultiplayerQaRead("story", () => { readOrder.Add(1); throw new IOException("private path"); }),
            new MultiplayerQaRead("pressure", () => { readOrder.Add(2); return "authority=Ready players=UnsupportedMultiplayer"; })
        });
        Assert.Equal(new[] { 1, 2 }, readOrder);
        Assert.Equal("story: UNKNOWN (read failed)", lines[0]);
        Assert.Equal("pressure: authority=Ready players=UnsupportedMultiplayer", lines[1]);
        Assert.DoesNotContain("private path", string.Join(" ", lines));
    }

    [Fact]
    public void Enabled_command_invokes_only_supplied_read_once()
    {
        var reads = 0;
        var lines = MultiplayerQaStatus.Execute(Array.Empty<string>(), true,
            () => { reads++; return new[] { "context=UnsupportedMultiplayer" }; });
        Assert.Equal(1, reads);
        Assert.Contains("context=UnsupportedMultiplayer", lines);
    }

    [Theory]
    [InlineData(Release1StoryHostContextReadStatus.Pending)]
    [InlineData(Release1StoryHostContextReadStatus.NotAuthoritative)]
    [InlineData(Release1StoryHostContextReadStatus.UnsupportedMultiplayer)]
    [InlineData(Release1StoryHostContextReadStatus.Faulted)]
    [InlineData(Release1StoryHostContextReadStatus.Ready)]
    public void Context_reader_preserves_actual_adapter_rejection(Release1StoryHostContextReadStatus status)
    {
        var context = new CompositionFakeStoryContext { Status = status };
        Assert.Equal(status.ToString(), MultiplayerQaStatus.ReadContext(context));
    }
}
