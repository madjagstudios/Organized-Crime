using System.Buffers.Binary;
using System.Diagnostics.CodeAnalysis;
using OrganizedCrime.Model.Multiplayer;

namespace OrganizedCrime.Core.Multiplayer;

/// <summary>A decoded, immutable hello. Its hash is copied from the input frame.</summary>
public sealed class OcHello
{
    private readonly byte[] _manifestHash;
    public OcBuildFingerprint Fingerprint { get; }
    public ReadOnlySpan<byte> ManifestHash => _manifestHash;
    public ushort SendCounter { get; }

    internal OcHello(OcBuildFingerprint fingerprint, ReadOnlySpan<byte> manifestHash, ushort sendCounter)
    {
        Fingerprint = fingerprint;
        _manifestHash = manifestHash.ToArray();
        SendCounter = sendCounter;
    }
}

/// <summary>
/// Fixed 56-byte hello, bounded before decoding. All integers are little-endian.
/// No strings or variable-length fields are accepted.
/// <list type="table">
/// <listheader><term>Offset / size</term><description>Field</description></listheader>
/// <item><term>0 / 4</term><description>Magic: ASCII OCMP (u32 0x504D434F)</description></item>
/// <item><term>4 / 2</term><description>Protocol version (u16)</description></item>
/// <item><term>6 / 16</term><description>Build ID, Guid.TryWriteBytes order:
/// first 4-, 2-, 2-byte fields little-endian, remaining eight bytes in display order.</description></item>
/// <item><term>22 / 32</term><description>Raw manifest SHA-256</description></item>
/// <item><term>54 / 2</term><description>Send counter (u16, opaque retry metadata)</description></item>
/// </list>
/// Only protocol 1 is known by default. Explicit additional known versions must
/// use this same envelope; recognition allows admission to report Mismatch.
/// </summary>
public sealed class OcHelloCodec
{
    public const ushort CurrentProtocolVersion = 1;
    public const uint Magic = 0x504D434F;
    public const int MagicOffset = 0;
    public const int ProtocolOffset = MagicOffset + sizeof(uint);
    public const int BuildIdOffset = ProtocolOffset + sizeof(ushort);
    public const int BuildIdSize = 16;
    public const int ManifestHashOffset = BuildIdOffset + BuildIdSize;
    public const int ManifestHashSize = 32;
    public const int SendCounterOffset = ManifestHashOffset + ManifestHashSize;
    public const int FrameSize = SendCounterOffset + sizeof(ushort);

    private readonly HashSet<ushort> _knownProtocols;

    public OcHelloCodec(IEnumerable<ushort>? knownProtocolVersions = null)
    {
        _knownProtocols = new HashSet<ushort>(
            knownProtocolVersions ?? new[] { CurrentProtocolVersion });
    }

    public bool IsKnownProtocol(ushort version) => _knownProtocols.Contains(version);

    public static byte[] Encode(OcBuildFingerprint fingerprint, ReadOnlySpan<byte> manifestHash,
        ushort sendCounter)
    {
        if (manifestHash.Length != ManifestHashSize)
            throw new ArgumentException("Manifest hash must contain 32 bytes.", nameof(manifestHash));

        var frame = new byte[FrameSize];
        BinaryPrimitives.WriteUInt32LittleEndian(frame.AsSpan(MagicOffset), Magic);
        BinaryPrimitives.WriteUInt16LittleEndian(frame.AsSpan(ProtocolOffset), fingerprint.ProtocolVersion);
        fingerprint.BuildId.TryWriteBytes(frame.AsSpan(BuildIdOffset, BuildIdSize));
        manifestHash.CopyTo(frame.AsSpan(ManifestHashOffset, ManifestHashSize));
        BinaryPrimitives.WriteUInt16LittleEndian(frame.AsSpan(SendCounterOffset), sendCounter);
        return frame;
    }

    public bool TryDecode(ReadOnlySpan<byte> frame, [NotNullWhen(true)] out OcHello? hello)
    {
        hello = null;
        if (frame.Length != FrameSize)
            return false;
        if (BinaryPrimitives.ReadUInt32LittleEndian(frame.Slice(MagicOffset)) != Magic)
            return false;
        var protocol = BinaryPrimitives.ReadUInt16LittleEndian(frame.Slice(ProtocolOffset));
        if (!IsKnownProtocol(protocol))
            return false;

        hello = new OcHello(
            new OcBuildFingerprint(protocol, new Guid(frame.Slice(BuildIdOffset, BuildIdSize))),
            frame.Slice(ManifestHashOffset, ManifestHashSize),
            BinaryPrimitives.ReadUInt16LittleEndian(frame.Slice(SendCounterOffset)));
        return true;
    }
}
