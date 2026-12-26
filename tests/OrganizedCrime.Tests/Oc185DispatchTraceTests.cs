using OrganizedCrime.Runtime;
using Xunit;
namespace OrganizedCrime.Tests;
public sealed class Oc185DispatchTraceTests
{
    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Oc185_dispatch_trace_separates_sweep_guard_and_native_return_without_retry(bool throws)
    {
        var guard = new OcNativeDispatchPoolGuard();
        var calls = new List<string>();
        var dispatches = 0;
        var error = Record.Exception(() => guard.Dispatch(() => 2, i => "native-" + i, _ => 7,
            () => { dispatches++; calls.Add("native body"); if (throws) throw new InvalidOperationException(); }, calls.Add));
        Assert.Equal(1, dispatches);
        if (throws) Assert.IsType<InvalidOperationException>(error); else Assert.Null(error);
        var expected = new List<string> { "pool sweep enter", "pool sweep return", "pool guard return", "native Dispatch enter", "native body" };
        if (!throws) expected.Add("native Dispatch return");
        Assert.Equal(expected, calls);
    }
    [Fact]
    public void Oc185_trace_sink_failure_never_changes_dispatch_behavior()
    {
        var calls = 0;
        new OcNativeDispatchPoolGuard().Dispatch(() => 0, _ => (string?)null, _ => 0,
            () => calls++, _ => throw new InvalidOperationException("logger"));
        Assert.Equal(1, calls);
    }
}
