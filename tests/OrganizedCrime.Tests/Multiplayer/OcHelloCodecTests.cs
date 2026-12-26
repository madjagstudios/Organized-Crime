using System.Buffers.Binary;
using OrganizedCrime.Core.Multiplayer;
using OrganizedCrime.Model.Multiplayer;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

// OC-199: fixed framing and compatibility classification are separate decisions.
public sealed class OcHelloCodecTests
{
    internal static readonly OcBuildFingerprint Fingerprint =
        new(1, Guid.Parse("00112233-4455-6677-8899-aabbccddeeff"));
    internal static byte[] Hash => Enumerable.Range(0, 32).Select(n => (byte)n).ToArray();
    internal static byte[] Frame(ushort counter = 1) => OcHelloCodec.Encode(Fingerprint, Hash, counter);

    [Fact]
    public void Oc199_encoding_matches_independent_wire_vector_and_round_trips()
    {
        var bytes = OcHelloCodec.Encode(Fingerprint, Hash, 0x1234);
        Assert.Equal(Convert.FromHexString(
            "4F434D50010033221100554477668899AABBCCDDEEFF" +
            "000102030405060708090A0B0C0D0E0F101112131415161718191A1B1C1D1E1F3412"), bytes);
        Assert.InRange(bytes.Length, 1, 256);
        Assert.True(new OcHelloCodec().TryDecode(bytes, out var hello));
        Assert.NotNull(hello);
        Assert.Equal(Fingerprint, hello!.Fingerprint);
        Assert.Equal(Hash, hello.ManifestHash.ToArray());
        Assert.Equal((ushort)0x1234, hello.SendCounter);
        bytes[OcHelloCodec.ManifestHashOffset] ^= 0xff;
        Assert.Equal(Hash, hello.ManifestHash.ToArray());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(55)]
    [InlineData(57)]
    [InlineData(256)]
    [InlineData(257)]
    [InlineData(4096)]
    public void Oc199_wrong_frame_length_is_malformed(int length)
    {
        var bytes = new byte[length];
        Frame().AsSpan(0, Math.Min(length, OcHelloCodec.FrameSize)).CopyTo(bytes);
        Assert.False(new OcHelloCodec().TryDecode(bytes, out var hello));
        Assert.Null(hello);
    }

    [Fact]
    public void Oc199_every_truncation_and_each_magic_byte_is_rejected()
    {
        var frame = Frame();
        var codec = new OcHelloCodec();
        for (var length = 0; length < frame.Length; length++)
            Assert.False(codec.TryDecode(frame.AsSpan(0, length), out _));
        for (var index = 0; index < 4; index++)
        {
            var bad = Frame();
            bad[index] ^= 1;
            Assert.False(codec.TryDecode(bad, out _));
        }
    }

    [Theory]
    [InlineData(0)]
    [InlineData(2)]
    [InlineData(65535)]
    public void Oc199_unknown_protocol_is_malformed(int protocol)
    {
        var frame = Frame();
        BinaryPrimitives.WriteUInt16LittleEndian(frame.AsSpan(OcHelloCodec.ProtocolOffset), (ushort)protocol);
        Assert.False(new OcHelloCodec().TryDecode(frame, out _));
    }

    [Fact]
    public void Oc199_explicitly_known_other_protocol_decodes_for_later_mismatch()
    {
        var codec = new OcHelloCodec(new ushort[] { 1, 2 });
        var frame = OcHelloCodec.Encode(new OcBuildFingerprint(2, Fingerprint.BuildId), Hash, 1);
        Assert.True(codec.TryDecode(frame, out var hello));
        Assert.Equal((ushort)2, hello!.Fingerprint.ProtocolVersion);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(31)]
    [InlineData(33)]
    public void Oc199_encoder_requires_exact_manifest_hash_length(int length) =>
        Assert.Throws<ArgumentException>(() => OcHelloCodec.Encode(Fingerprint, new byte[length], 1));

    [Fact]
    public void Oc199_known_version_set_is_snapshotted()
    {
        var versions = new ushort[] { 1 };
        var codec = new OcHelloCodec(versions);
        versions[0] = 2;
        Assert.True(codec.TryDecode(Frame(), out _));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(65535)]
    public void Oc199_send_counter_is_an_opaque_unsigned_field(int counter)
    {
        Assert.True(new OcHelloCodec().TryDecode(Frame((ushort)counter), out var hello));
        Assert.Equal((ushort)counter, hello!.SendCounter);
    }
}
