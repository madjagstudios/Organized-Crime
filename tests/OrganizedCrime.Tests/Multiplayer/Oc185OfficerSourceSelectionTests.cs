using OrganizedCrime.Core.Multiplayer;
using OrganizedCrime.Runtime.Multiplayer;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

public sealed class Oc185OfficerSourceSelectionTests
{
    [Theory]
    [InlineData("officergreen,officerz,officera", "officergreen")]
    [InlineData("officerz,officera,officergreen", "officergreen")]
    [InlineData("officerz,officera", "officera")]
    [InlineData("officera,officerz", "officera")]
    [InlineData("officergreen,officergreen,officerz,officera", "officera")]
    [InlineData("officera,officera,officerz", "officerz")]
    [InlineData("officerz,officerA,officera", "officerA")]
    [InlineData("officergreen,officergreen", null)]
    [InlineData("", null)]
    public void Oc185_usable_candidates_have_fixed_order_and_duplicate_ids_are_excluded(string ids, string? expected)
    {
        Assert.Equal(expected, new OcOfficerSourceSelection().Select(ids.Split(',', StringSplitOptions.RemoveEmptyEntries)));
    }

    [Theory]
    [InlineData("officer_bailey", 1693455147191399215UL, true)]
    [InlineData("officer_bailey", 0UL, false)]
    [InlineData("officer_bailey", 1693455147191399216UL, false)]
    [InlineData("officer_davis", 1693455147191399215UL, false)]
    [InlineData(null, 1693455147191399215UL, false)]
    public void Dormant_source_requires_both_the_authored_scene_identity_and_native_id(string? id, ulong sceneId, bool expected) =>
        Assert.Equal(expected, OcOfficerSourceSelection.IsSceneTemplate(id, sceneId));

    [Fact]
    public void Oc185_faulted_sources_stay_excluded_across_successive_rebuilds_until_reset()
    {
        var selection = new OcOfficerSourceSelection();
        var ids = new[] { "officerz", "officergreen", "officera" };
        Assert.Equal("officergreen", selection.Select(ids));
        selection.Fault("officergreen");
        Assert.Equal("officera", selection.Select(ids));
        Assert.Equal("officera", selection.Select(ids.Reverse()));
        selection.Fault("officera");
        Assert.Equal("officerz", selection.Select(ids));
        selection.Fault("officerz");
        Assert.Null(selection.Select(ids));
        selection.Reset();
        Assert.Equal("officergreen", selection.Select(ids));
    }

    [Theory]
    [InlineData("officergreen", true)]
    [InlineData("officera", false)]
    public void Oc185_different_source_with_identical_layout_is_refused(string guestSource, bool matches)
    {
        var hostRegistry = new OcPrefabRegistry();
        var guestRegistry = new OcPrefabRegistry();
        hostRegistry.RegisterOfficer(_ => new Registration(), true, "officergreen");
        guestRegistry.RegisterOfficer(_ => new Registration(), false, guestSource);
        Assert.Equal("OC_OfficerTemplate:source=" + guestSource, Assert.Single(guestRegistry.Manifest.Entries).StableName);
        Assert.Equal(matches, hostRegistry.Manifest.Hash().SequenceEqual(guestRegistry.Manifest.Hash()));
        var fingerprint = OcHelloCodecTests.Fingerprint;
        var admission = new OcPeerAdmission(0, fingerprint, hostRegistry.Manifest.Hash(), "2.1.0");
        admission.Connected(42, TimeSpan.Zero);
        var actions = admission.Hello(42, OcHelloCodec.Encode(fingerprint, guestRegistry.Manifest.Hash(), 1), TimeSpan.FromSeconds(1));
        Assert.Equal(matches ? OcPeerState.Ready : OcPeerState.Mismatch, admission.GetState(42));
        Assert.Equal(matches, actions.Any(a => a is OcPeerAction.Admit));
        Assert.Equal(!matches, actions.Any(a => a is OcPeerAction.Kick));
    }

    private sealed class Registration : IOcPrefabRegistration
    {
        public int Count { get; private set; }
        public ushort PrefabId => 0;
        public ushort CollectionId => 65001;
        public void Add() => Count++;
        public bool Resolves(bool asServer, ushort prefabId) => true;
        public IReadOnlyList<string> ReadBehaviourSignature() => new[] { "Officer", "Child.Movement" };
    }
}
