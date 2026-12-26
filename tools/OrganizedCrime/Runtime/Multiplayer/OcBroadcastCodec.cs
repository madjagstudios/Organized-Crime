using System.Text;

namespace OrganizedCrime.Runtime.Multiplayer;

/// <summary>Bounded wire envelope shared by native delegates and fake byte transports.</summary>
internal static class OcBroadcastCodec
{
    internal static void Write(byte[] frame, Action<byte> write)
    {
        if (frame.Length > 256) throw new ArgumentException("OC broadcast exceeds 256 bytes.");
        write((byte)frame.Length); write((byte)(frame.Length >> 8));
        foreach (var b in frame) write(b);
    }
    internal static byte[] Read(Func<int> remaining, Func<byte> read, int max)
    {
        if (remaining() < 2) return Array.Empty<byte>();
        var length = read() | read() << 8;
        if (length > max || length > remaining()) return Array.Empty<byte>();
        var frame = new byte[length];
        for (var i = 0; i < length; i++) frame[i] = read();
        return frame;
    }
    internal static byte[] Reject(string version, OcRejectReason reason)
    {
        if (string.IsNullOrWhiteSpace(version) || version.Length > 64 || version.Any(c => c < 32 || c > 126))
            throw new ArgumentException("OC version must be printable ASCII, 1-64 bytes.");
        return new[] { (byte)reason }.Concat(Encoding.ASCII.GetBytes(version)).ToArray();
    }
    internal static bool TryReject(byte[] frame, out string version, out OcRejectReason reason)
    {
        version = ""; reason = default;
        if (frame.Length < 2 || frame.Length > 65 || frame.Skip(1).Any(b => b < 32 || b > 126)) return false;
        reason = (OcRejectReason)frame[0];
        if (!Enum.IsDefined(typeof(OcRejectReason), reason)) return false;
        version = Encoding.ASCII.GetString(frame, 1, frame.Length - 1);
        return !string.IsNullOrWhiteSpace(version);
    }
}
