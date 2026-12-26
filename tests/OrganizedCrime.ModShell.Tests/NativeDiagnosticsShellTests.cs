using System.Reflection;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Native;
using OrganizedCrime.Runtime.Composition;
using Xunit;

// The shell owns process-wide OrganizedCrimeLog sinks. New constructor tests
// exercise that same state, so separate test classes must not race those sinks.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace OrganizedCrime.ModShell.Tests;

public sealed class NativeDiagnosticsShellTests
{
    [Fact]
    public void Oc156_real_constructor_and_initialization_defer_catalog_then_check_once_across_reinit()
    {
        var calls = 0;
        using var scope = new ShellScope();
        NativeContractCatalog.Override.Value = () => { calls++; return Array.Empty<NativeContractSet>(); };
        var mod = new OrganizedCrimeMod();
        Assert.Equal(0, calls);
        mod.OnInitializeMelon();
        Assert.Equal(1, calls);
        Assert.Single(mod.LoggerInstance.Information, line => line == "native contract: 0 ok");
        mod.OnDeinitializeMelon();
        mod.OnInitializeMelon();
        Assert.Equal(1, calls);
        Assert.Single(mod.LoggerInstance.Information, line => line == "native contract: 0 ok");
        Assert.Equal(2, mod.LoggerInstance.Information.Count(line => line.StartsWith("v1.0.1 ready;", StringComparison.Ordinal)));
        mod.OnDeinitializeMelon();
    }

    [Theory]
    [InlineData("catalog")]
    [InlineData("consumer")]
    [InlineData("information")]
    [InlineData("warning")]
    public void Oc156_real_initialize_survives_catalog_consumer_and_diagnostic_sink_failures(string failure)
    {
        using var scope = new ShellScope();
        var attempts = 0;
        NativeContractCatalog.Override.Value = () =>
        {
            attempts++;
            if (failure is "catalog" or "warning") throw new TypeLoadException("missing catalog dependency");
            if (failure == "consumer") return new[] { new NativeContractSet("missing", () => throw new TypeLoadException("missing consumer dependency")) };
            return Array.Empty<NativeContractSet>();
        };
        var mod = new OrganizedCrimeMod();
        mod.LoggerInstance.ThrowOnInformation = line => failure == "information" && line.StartsWith("native contract:", StringComparison.Ordinal);
        mod.LoggerInstance.ThrowOnWarning = failure == "warning";
        mod.OnInitializeMelon();
        Assert.Equal(1, attempts);
        Assert.True((bool)typeof(OrganizedCrimeMod).GetField("_initialized", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(mod)!);
        Assert.Single(mod.LoggerInstance.Information, line => line.StartsWith("v1.0.1 ready;", StringComparison.Ordinal));
        Assert.NotNull(typeof(OrganizedCrimeMod).GetField("_root", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(mod));
        mod.LoggerInstance.ThrowOnWarning = false;
        mod.OnDeinitializeMelon();
        mod.OnInitializeMelon();
        Assert.Equal(1, attempts);
        mod.OnDeinitializeMelon();
    }

    private sealed class ShellScope : IDisposable
    {
        private readonly Action<string>? _diagnostic = OrganizedCrimeLog.DiagnosticSink;
        private readonly Action _flush = OrganizedCrimeLog.FlushWarningSummaries;
        private readonly Action<string> _response = OrganizedCrimeLog.CommandResponse;
        private readonly bool _keys = MelonEngineAdapters.OwnerQaKeys;
        public ShellScope() => MelonEngineAdapters.OwnerQaKeys = false;
        public void Dispose()
        {
            NativeContractCatalog.Override.Value = null;
            OrganizedCrimeLog.DiagnosticSink = _diagnostic;
            OrganizedCrimeLog.FlushWarningSummaries = _flush;
            OrganizedCrimeLog.CommandResponse = _response;
            MelonEngineAdapters.OwnerQaKeys = _keys;
        }
    }
}
