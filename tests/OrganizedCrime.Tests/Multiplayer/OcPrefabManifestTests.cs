using System.Globalization;
using System.Security.Cryptography;
using OrganizedCrime.Model.Multiplayer;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

// OC-185: ordered, immutable compatibility evidence without engine references.
public sealed class OcPrefabManifestTests
{
    private static OcPrefabManifest.Entry Entry(string family = "A", ushort collection = 0x1234,
        ushort prefab = 0x5678, string name = "B", string[]? behaviours = null) =>
        new(family, collection, prefab, name, behaviours ?? new[] { "C", "D" });

    [Theory]
    [InlineData(false, "4F432D50524546414253010000000000")]
    [InlineData(true, "4F432D5052454641425301000100000001000000413412785601000000420200000001000000430100000044")]
    public void Oc185_hash_matches_independent_canonical_byte_vector(bool one, string hex)
    {
        var manifest = new OcPrefabManifest(one ? new[] { Entry() } : Array.Empty<OcPrefabManifest.Entry>());
        Assert.Equal(SHA256.HashData(Convert.FromHexString(hex)), manifest.Hash());
        Assert.Equal(32, manifest.Hash().Length);
    }

    [Fact]
    public void Oc185_all_three_families_are_stable_across_cultures_and_instances()
    {
        var entries = new[]
        {
            Entry("Warehouse", 65000, 0), Entry("Officer", 65001, 0), Entry("Checkpoint", 65002, 0)
        };
        var expected = new OcPrefabManifest(entries).Hash();
        var previous = CultureInfo.CurrentCulture;
        try
        {
            foreach (var culture in new[] { "en-US", "tr-TR", "fr-FR" })
            {
                CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
                Assert.Equal(expected, new OcPrefabManifest(entries).Hash());
            }
        }
        finally { CultureInfo.CurrentCulture = previous; }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    [InlineData(3)]
    [InlineData(4)]
    [InlineData(5)]
    [InlineData(6)]
    public void Oc185_each_field_and_behaviour_order_changes_hash(int field)
    {
        var changed = field switch
        {
            0 => Entry(family: "Other"),
            1 => Entry(collection: 1),
            2 => Entry(prefab: 1),
            3 => Entry(name: "Other"),
            4 => Entry(behaviours: new[] { "C", "Other" }),
            5 => Entry(behaviours: new[] { "D", "C" }),
            _ => Entry(behaviours: new[] { "C" })
        };
        Assert.NotEqual(new OcPrefabManifest(new[] { Entry() }).Hash(),
            new OcPrefabManifest(new[] { changed }).Hash());
    }

    [Fact]
    public void Oc185_registration_order_and_string_boundaries_are_significant()
    {
        var first = Entry("Warehouse", 65000);
        var second = Entry("Officer", 65001);
        Assert.NotEqual(new OcPrefabManifest(new[] { first, second }).Hash(),
            new OcPrefabManifest(new[] { second, first }).Hash());
        Assert.NotEqual(new OcPrefabManifest(new[] { Entry(behaviours: new[] { "AB", "C" }) }).Hash(),
            new OcPrefabManifest(new[] { Entry(behaviours: new[] { "A", "BC" }) }).Hash());
        Assert.NotEqual(new OcPrefabManifest(new[] { Entry(behaviours: Array.Empty<string>()) }).Hash(),
            new OcPrefabManifest(new[] { Entry(behaviours: new[] { "" }) }).Hash());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public void Oc185_non_ascii_in_any_name_is_rejected(int field)
    {
        Assert.Throws<ArgumentException>(() => Entry(
            family: field == 0 ? "\u00e9" : "A",
            name: field == 1 ? "\u0130" : "B",
            behaviours: field == 2 ? new[] { "\ud83d\ude00" } : new[] { "C" }));
    }

    [Fact]
    public void Oc185_snapshots_inputs_and_does_not_expose_mutable_collections()
    {
        var behaviours = new[] { "C", "D" };
        var entry = Entry(behaviours: behaviours);
        var entries = new[] { entry };
        var manifest = new OcPrefabManifest(entries);
        var expected = manifest.Hash();
        behaviours[0] = "Changed";
        entries[0] = Entry("Changed");
        manifest.Hash()[0] ^= 0xff;
        Assert.Equal(expected, manifest.Hash());
        Assert.Same(entry, Assert.Single(manifest.Entries));
        Assert.Equal(new[] { "C", "D" }, entry.BehaviourSignature);
        Assert.Throws<NotSupportedException>(() =>
            ((IList<OcPrefabManifest.Entry>)manifest.Entries)[0] = Entry());
        Assert.Throws<NotSupportedException>(() => ((IList<string>)entry.BehaviourSignature)[0] = "Changed");
    }

    [Fact]
    public void Oc185_null_inputs_are_rejected()
    {
        Assert.Throws<ArgumentNullException>(() => new OcPrefabManifest(null!));
        Assert.Throws<ArgumentException>(() => new OcPrefabManifest(new OcPrefabManifest.Entry[] { null! }));
        Assert.Throws<ArgumentNullException>(() => Entry(family: null!));
        Assert.Throws<ArgumentNullException>(() => Entry(name: null!));
        Assert.Throws<ArgumentNullException>(() => new OcPrefabManifest.Entry("A", 0, 0, "B", null!));
        Assert.Throws<ArgumentNullException>(() => Entry(behaviours: new string[] { null! }));
    }

    [Fact]
    public void Oc185_build_fingerprint_preserves_protocol_and_exact_mvid()
    {
        var id = Guid.Parse("00112233-4455-6677-8899-aabbccddeeff");
        var fingerprint = new OcBuildFingerprint(1, id);
        Assert.Equal((ushort)1, fingerprint.ProtocolVersion);
        Assert.Equal(id, fingerprint.BuildId);
        Assert.Equal(fingerprint, new OcBuildFingerprint(1, id));
        Assert.NotEqual(fingerprint, new OcBuildFingerprint(2, id));
        Assert.NotEqual(fingerprint, new OcBuildFingerprint(1, Guid.Empty));
    }
}
