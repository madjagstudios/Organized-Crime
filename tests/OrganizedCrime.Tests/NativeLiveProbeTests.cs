using OrganizedCrime.Runtime.Native;
using OrganizedCrime.Runtime.Composition;
using Xunit;

namespace OrganizedCrime.Tests;

[Collection("OC-151 composition scope")]
public sealed class NativeLiveProbeTests
{
    [Fact]
    public void Oc156_reader_and_logger_failures_are_independent_and_never_retry()
    {
        var runner = new NativeLiveProbes();
        var reads = new List<string>();
        var warnings = new List<string>();
        IEnumerable<NativeLiveProbe> Create() => new[]
        {
            new NativeLiveProbe("bad", () => { reads.Add("bad"); throw new TypeLoadException("missing wrapper"); }),
            new NativeLiveProbe("good", () => { reads.Add("good"); return "present"; }),
            new NativeLiveProbe("last", () => { reads.Add("last"); return "4"; }),
        };
        runner.RunOnce(Create, _ => throw new InvalidOperationException("log sink"), warnings.Add);
        runner.RunOnce(Create, _ => { }, warnings.Add);
        Assert.Equal(new[] { "bad", "good", "last" }, reads);
        Assert.Single(warnings, line => line.Contains("bad: TypeLoadException", StringComparison.Ordinal));
    }

    [Fact]
    public void Oc156_factory_failure_is_consumed_even_when_warning_sink_throws()
    {
        var runner = new NativeLiveProbes();
        var attempts = 0;
        IEnumerable<NativeLiveProbe> Create() { attempts++; throw new TypeLoadException("missing type"); }
        runner.RunOnce(Create, _ => { }, _ => throw new InvalidOperationException("warning sink"));
        runner.RunOnce(Create, _ => { }, _ => { });
        Assert.Equal(1, attempts);
    }

    [Fact]
    public void Oc156_live_probe_attempt_is_atomic()
    {
        var runner = new NativeLiveProbes();
        var reads = 0;
        Parallel.For(0, 32, _ => runner.RunOnce(
            () => new[] { new NativeLiveProbe("atomic", () => { Interlocked.Increment(ref reads); return "ok"; }) },
            _ => { }, _ => { }));
        Assert.Equal(1, reads);
    }

    [Fact]
    public void Oc156_lazy_lifetime_uses_one_runner_for_concurrent_load_callbacks()
    {
        var lifetime = new OcCompositionLifetime();
        var reads = 0;
        Parallel.For(0, 32, _ => lifetime.ReadNativeProbes(
            () => new[] { new NativeLiveProbe("lifetime", () => { Interlocked.Increment(ref reads); return "ok"; }) },
            _ => { }, _ => { }));
        Assert.Equal(1, reads);
    }
    [Fact]
    public void Oc156_composition_reads_only_after_load_and_once_across_later_loads_and_rebuild()
    {
        var lifetime = new OcCompositionLifetime();
        var reads = 0;
        using (var built = new CompositionScope(engine => engine.NativeProbeFactory =
            () => throw new InvalidOperationException("Build must not create probe readers"), lifetime: lifetime))
        {
            Assert.Equal(0, built.Engine.NativeProbeFactoryCalls);
            Assert.Equal(0, reads);
        }
        // The built gameplay graph's Chapter3 clock deliberately calls Unity.Time.
        // Exercise the real root/fanout tail with empty optional gameplay slots,
        // keeping the same lifetime whose actual Build just completed above.
        using (var first = new CompositionScope(engine => engine.NativeProbeFactory =
            () => new[] { new NativeLiveProbe("sample", () => { reads++; return "ready"; }) }, build: false, lifetime: lifetime))
        {
            Assert.Equal(0, reads);
            Assert.Equal(0, first.Engine.NativeProbeFactoryCalls);
            first.Root.Lifecycle.HandlePreSceneChange();
            first.Root.Lifecycle.HandlePreLoad();
            Assert.Equal(0, reads);
            first.Root.Lifecycle.HandleLoadComplete();
            first.Root.Lifecycle.HandleLoadComplete();
            Assert.Equal(1, reads);
            Assert.Equal(1, first.Engine.NativeProbeFactoryCalls);
            Assert.Single(first.Logs, line => line == "native probe: sample = ready");
        }
        using var second = new CompositionScope(build: false, lifetime: lifetime);
        second.Engine.NativeProbeFactory = () => throw new InvalidOperationException("must not retry after reinit");
        second.Root.Lifecycle.HandleLoadComplete();
        Assert.Equal(0, second.Engine.NativeProbeFactoryCalls);
        Assert.Equal(1, reads);
    }

    [Fact]
    public void Oc156_probe_failure_preserves_other_load_callbacks_and_later_gameplay_phases()
    {
        var trace = new List<string>();
        var lifetime = new OcCompositionLifetime();
        var engine = new FakeOcEngineAdapters();
        var tables = new LifecycleTables
        {
            LoadCompleteMain = new[] { new LifecycleStep("main", () => trace.Add("main")) },
            LoadCompleteTail = () => trace.Add("tail"),
            LoadCompleteProbes = () => lifetime.ReadNativeProbes(
                () => throw new TypeLoadException("probe factory"), _ => throw new Exception("log"), _ => throw new Exception("warn")),
            PreSceneChange = new[] { new LifecycleStep("next", () => trace.Add("next")) },
        };
        var fanout = new LifecycleFanout(tables, engine, () => OrganizedCrime.Runtime.OrganizedCrimeTimingReceipts.Disabled, lifetime);
        fanout.HandleLoadComplete();
        fanout.HandlePreSceneChange();
        Assert.Equal(new[] { "main", "tail", "next" }, trace);
    }
}
