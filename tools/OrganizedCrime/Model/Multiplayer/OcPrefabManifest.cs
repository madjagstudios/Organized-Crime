using System.Buffers.Binary;
using System.Security.Cryptography;
using System.Text;

namespace OrganizedCrime.Model.Multiplayer;

/// <summary>
/// Immutable snapshot of entries in registration order. Behaviour signatures
/// are ordered type-name strings supplied by the caller; no engine inspection.
/// </summary>
public sealed class OcPrefabManifest
{
    public sealed class Entry
    {
        public string Family { get; }
        public ushort CollectionId { get; }
        public ushort PrefabId { get; }
        public string StableName { get; }
        public IReadOnlyList<string> BehaviourSignature { get; }

        public Entry(string family, ushort collectionId, ushort prefabId,
            string stableName, IEnumerable<string> behaviourSignature)
        {
            RequireAscii(family, nameof(family));
            RequireAscii(stableName, nameof(stableName));
            ArgumentNullException.ThrowIfNull(behaviourSignature);
            var signature = behaviourSignature.ToArray();
            foreach (var name in signature)
                RequireAscii(name, nameof(behaviourSignature));

            Family = family;
            CollectionId = collectionId;
            PrefabId = prefabId;
            StableName = stableName;
            BehaviourSignature = Array.AsReadOnly(signature);
        }
    }

    public IReadOnlyList<Entry> Entries { get; }

    public OcPrefabManifest(IEnumerable<Entry> entries)
    {
        ArgumentNullException.ThrowIfNull(entries);
        var snapshot = entries.ToArray();
        if (snapshot.Any(entry => entry is null))
            throw new ArgumentException("Manifest entries cannot be null.", nameof(entries));
        Entries = Array.AsReadOnly(snapshot);
    }

    /// <summary>
    /// SHA-256 over the following canonical encoding. All integers are unsigned
    /// little-endian. All strings are exact ASCII bytes prefixed by a u32 byte
    /// length, with no terminator, case folding, culture conversion or sorting.
    /// <list type="table">
    /// <listheader><term>Field</term><description>Encoding</description></listheader>
    /// <item><term>Domain</term><description>10 raw ASCII bytes: OC-PREFABS</description></item>
    /// <item><term>Schema</term><description>u16 value 1</description></item>
    /// <item><term>Entry count</term><description>u32</description></item>
    /// <item><term>Each entry, in registration order</term><description>
    /// Family string, u16 collection ID, u16 prefab ID, stable-name string,
    /// u32 behaviour count, then each behaviour type-name string in supplied order.
    /// </description></item>
    /// </list>
    /// Empty manifests and empty strings have explicit zero counts/lengths.
    /// The returned 32-byte digest is a fresh array owned by the caller.
    /// </summary>
    public byte[] Hash()
    {
        using var bytes = new MemoryStream();
        bytes.Write(Encoding.ASCII.GetBytes("OC-PREFABS"));
        WriteUInt16(bytes, 1);
        WriteUInt32(bytes, (uint)Entries.Count);
        foreach (var entry in Entries)
        {
            WriteString(bytes, entry.Family);
            WriteUInt16(bytes, entry.CollectionId);
            WriteUInt16(bytes, entry.PrefabId);
            WriteString(bytes, entry.StableName);
            WriteUInt32(bytes, (uint)entry.BehaviourSignature.Count);
            foreach (var name in entry.BehaviourSignature)
                WriteString(bytes, name);
        }
        bytes.Position = 0;
        using var sha256 = SHA256.Create();
        return sha256.ComputeHash(bytes);
    }

    private static void RequireAscii(string value, string parameter)
    {
        ArgumentNullException.ThrowIfNull(value, parameter);
        if (value.Any(c => c > 127))
            throw new ArgumentException("Manifest names must be ASCII.", parameter);
    }

    private static void WriteString(Stream stream, string value)
    {
        WriteUInt32(stream, (uint)value.Length);
        stream.Write(Encoding.ASCII.GetBytes(value));
    }

    private static void WriteUInt16(Stream stream, ushort value)
    {
        Span<byte> bytes = stackalloc byte[sizeof(ushort)];
        BinaryPrimitives.WriteUInt16LittleEndian(bytes, value);
        stream.Write(bytes);
    }

    private static void WriteUInt32(Stream stream, uint value)
    {
        Span<byte> bytes = stackalloc byte[sizeof(uint)];
        BinaryPrimitives.WriteUInt32LittleEndian(bytes, value);
        stream.Write(bytes);
    }
}
