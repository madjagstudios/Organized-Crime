using OrganizedCrime.Runtime.Native;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class NativeMetadataEvidenceTests
{
    private static NativeMethodContract Method(string name, Type[] parameters) =>
        new("evidence", typeof(Forwarder), name, parameters, typeof(int), false, true);

    [Fact]
    public void Oc156_managed_forwarding_pin_checks_target_and_preceding_false_without_invocation()
    {
        var source = Method(nameof(Forwarder.Read), new[] { typeof(int) });
        var target = new NativeMethodContract("evidence", typeof(Target), nameof(Target.Read),
            new[] { typeof(int), typeof(bool) }, typeof(int), false, true);
        var pin = new NativeFirstCallContract("evidence", source, target, 0x16);
        Assert.Empty(NativeContractCheck.Verify(new[] { pin }).Warnings);
        Assert.Single(NativeContractCheck.Verify(new[] { pin with { PrecedingOpcode = 0x17 } }).Warnings);
        Assert.Single(NativeContractCheck.Verify(new[] { pin with { Target = target with { Name = "Missing" } } }).Warnings);
        Assert.Single(NativeContractCheck.Verify(new[] { pin with { Method = source with { Name = nameof(Forwarder.NoCall) } } }).Warnings);
    }

    [Fact]
    public void Oc156_assembly_version_and_informational_prefix_are_metadata_pins()
    {
        var pin = new NativeAssemblyVersionContract("evidence", typeof(Forwarder), new Version(1, 0, 0, 0), "1.0.0");
        Assert.Empty(NativeContractCheck.Verify(new[] { pin }).Warnings);
        Assert.Single(NativeContractCheck.Verify(new[] { pin with { Version = new Version(9, 0) } }).Warnings);
        Assert.Single(NativeContractCheck.Verify(new[] { pin with { InformationalVersionPrefix = "missing" } }).Warnings);
    }

    [Fact]
    public void Alternate_build_requires_the_same_assembly_version_and_a_nonempty_matching_prefix()
    {
        var pin = new NativeAssemblyVersionContract("evidence", typeof(Forwarder), new Version(1, 0, 0, 0), "unlisted")
            { AlternateInformationalVersionPrefix = "1.0.0" };
        Assert.Empty(NativeContractCheck.Verify(new[] { pin }).Warnings);
        Assert.Single(NativeContractCheck.Verify(new[] { pin with { Version = new Version(2, 0, 0, 0) } }).Warnings);
        foreach (var other in new[] { "", " ", "1.0.0-beta.3" })
            Assert.Single(NativeContractCheck.Verify(new[] { pin with { AlternateInformationalVersionPrefix = other } }).Warnings);
    }

    public sealed class Forwarder
    {
        private readonly Target _target = new();
        public int Read(int count) => _target.Read(count, false);
        public int NoCall(int count) => count;
    }

    public class Target
    {
        public virtual int Read(int count, bool change) => throw new InvalidOperationException("metadata only");
    }
}
