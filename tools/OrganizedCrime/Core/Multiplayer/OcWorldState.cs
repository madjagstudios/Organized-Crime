using System.Buffers.Binary;

namespace OrganizedCrime.Core.Multiplayer;

// Presentation only. The guest never gets a persistence object, a world
// coordinate, an inventory, or a way to request an economic action.
internal readonly record struct OcPierView(int Level, int Stock, int Storage, int Units, int Capacity, bool Away)
{
    internal bool Valid => Level == 0 ? this == default :
        Level is >= 1 and <= 6 && Storage is >= 0 and <= 1_000_000 && Stock >= 0 && Stock <= Storage &&
        Capacity is > 0 and <= 1_000_000 && Units >= 0 && Units <= Capacity;
}

internal readonly record struct OcWorldState(bool Office, bool Unlocked, bool Warehouse, bool Docks, OcPierView Pier)
{
    // Format 1: version, flags, level, revision, four int32 counters. Always
    // a complete snapshot so late joins and retry after a missed send converge.
    internal const int Size = 23;
    internal bool Valid => (Office || !Unlocked) && (Warehouse || !Docks) && Pier.Valid;

    internal byte[] Encode(uint revision)
    {
        if (revision == 0 || !Valid) throw new InvalidOperationException("Invalid OC world snapshot.");
        var bytes = new byte[Size];
        bytes[0] = 1;
        bytes[1] = (byte)((Office ? 1 : 0) | (Unlocked ? 2 : 0) |
            (Warehouse ? 4 : 0) | (Docks ? 8 : 0) | (Pier.Away ? 16 : 0));
        bytes[2] = (byte)Pier.Level;
        BinaryPrimitives.WriteUInt32LittleEndian(bytes.AsSpan(3), revision);
        BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(7), Pier.Stock);
        BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(11), Pier.Storage);
        BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(15), Pier.Units);
        BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(19), Pier.Capacity);
        return bytes;
    }

    internal static bool TryRead(ReadOnlySpan<byte> bytes, out uint revision, out OcWorldState state)
    {
        revision = 0;
        state = default;
        if (bytes.Length != Size || bytes[0] != 1 || bytes[1] > 31) return false;
        var flags = bytes[1];
        var value = new OcWorldState((flags & 1) != 0, (flags & 2) != 0, (flags & 4) != 0, (flags & 8) != 0,
            new OcPierView(bytes[2], BinaryPrimitives.ReadInt32LittleEndian(bytes[7..]),
                BinaryPrimitives.ReadInt32LittleEndian(bytes[11..]), BinaryPrimitives.ReadInt32LittleEndian(bytes[15..]),
                BinaryPrimitives.ReadInt32LittleEndian(bytes[19..]), (flags & 16) != 0));
        if (!value.Valid) return false;
        revision = BinaryPrimitives.ReadUInt32LittleEndian(bytes[3..]);
        if (revision == 0) return false;
        state = value;
        return true;
    }
}

internal sealed class OcWorldReplication
{
    private readonly Dictionary<long, (OcWorldState State, TimeSpan Refresh)> _sent = new();
    private uint _outgoing, _incoming;
    internal OcWorldState? Received { get; private set; }

    internal void Publish(long token, bool ready, TimeSpan now, OcWorldState state, Action<byte[]> send)
    {
        if (!ready || token == 0 || !state.Valid) return;
        if (_sent.TryGetValue(token, out var last) && last.State == state && now < last.Refresh) return;
        send(state.Encode(++_outgoing));
        _sent[token] = (state, now + TimeSpan.FromSeconds(10));
    }

    internal bool Accept(bool connectedGuest, byte[] frame)
    {
        if (!connectedGuest || !OcWorldState.TryRead(frame, out var revision, out var next) ||
            revision <= _incoming) return false;
        _incoming = revision;
        bool changed = Received != next;
        Received = next;
        return changed;
    }

    internal void Forget(long token) => _sent.Remove(token);
    internal void Reset()
    {
        _sent.Clear();
        _incoming = _outgoing = 0;
        Received = null;
    }
}
