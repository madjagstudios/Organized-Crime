using OrganizedCrime.Core.Multiplayer;
using OrganizedCrime.Runtime.Multiplayer;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

public sealed class Oc190WorldTests
{
    private static readonly OcWorldState Full = new(true, true, true, true, new(6, 60, 800, 40, 80, true));

    [Fact]
    public void Every_expansion_and_the_empty_scene_round_trip()
    {
        for (int level = 0; level <= 6; ++level)
        {
            var state = level == 0 ? default : Full with { Pier = Full.Pier with { Level = level } };
            var bytes = state.Encode(0x12345678);
            Assert.Equal(23, bytes.Length);
            Assert.True(OcWorldState.TryRead(bytes, out var revision, out var result));
            Assert.Equal(0x12345678u, revision);
            Assert.Equal(state, result);
        }
        Assert.True(new OcPierView(1, 0, 0, 40, 80, false).Valid);
    }

    [Fact]
    public void Reject_incomplete_or_unknown_worlds_and_bad_counters_before_advancing_the_revision()
    {
        var world = new OcWorldReplication();
        var good = Full.Encode(2);
        for (int i = 0; i < good.Length; ++i)
            Assert.False(world.Accept(true, good[..i]));
        Assert.False(world.Accept(true, good.Append((byte)0).ToArray()));
        foreach (var offset in new[] { 0, 1, 2, 10, 14, 18, 22 })
        {
            var invalid = Full.Encode(99);
            invalid[offset] = 255;
            Assert.False(world.Accept(true, invalid));
        }
        foreach (var flags in new byte[] { 2, 8 })
        {
            var invalid = Full.Encode(99);
            invalid[1] = flags;
            Assert.False(world.Accept(true, invalid));
        }
        var zero = Full.Encode(1);
        zero[3] = 0;
        Assert.False(world.Accept(true, zero));
        Assert.False(world.Accept(false, good));
        Assert.Null(world.Received);
        Assert.True(world.Accept(true, good));
        Assert.False(world.Accept(true, default(OcWorldState).Encode(2)));
        Assert.False(world.Accept(true, default(OcWorldState).Encode(1)));
        Assert.Equal(Full, world.Received);
        Assert.False(world.Accept(true, Full.Encode(8)));
        Assert.False(world.Accept(true, default(OcWorldState).Encode(7)));
        Assert.True(world.Accept(true, default(OcWorldState).Encode(9)));
        Assert.Equal(default(OcWorldState), world.Received);
        world.Reset();
        Assert.Null(world.Received);
        Assert.True(world.Accept(true, Full.Encode(1)));
    }

    [Fact]
    public void Bounds_are_checked_before_either_peer_uses_the_state()
    {
        var p = Full.Pier;
        foreach (var invalid in new[]
        {
            p with { Level = 0 }, p with { Level = 7 }, p with { Stock = -1 },
            p with { Stock = p.Storage + 1 }, p with { Storage = int.MaxValue },
            p with { Units = p.Capacity + 1 }, p with { Units = -1 },
            p with { Capacity = 0 }, p with { Capacity = int.MaxValue }
        })
        {
            var state = Full with { Pier = invalid };
            Assert.False(state.Valid);
            Assert.Throws<InvalidOperationException>(() => state.Encode(1));
            new OcWorldReplication().Publish(1, true, default, state, _ => throw new Exception());
        }
    }

    [Fact]
    public void Reliable_changes_refresh_and_retries_are_per_admitted_peer()
    {
        var sender = new OcWorldReplication();
        var frames = new List<byte[]>();
        void Send(long token, int at, bool ready = true) =>
            sender.Publish(token, ready, TimeSpan.FromSeconds(at), Full, frames.Add);
        Send(0, 0);
        Send(1, 0, false);
        Assert.Empty(frames);
        Assert.Throws<IOException>(() => sender.Publish(1, true, default, Full, _ => throw new IOException()));
        Send(1, 1);
        Send(1, 9);
        Assert.Single(frames);
        Send(2, 9);
        Send(1, 11);
        Assert.Equal(3, frames.Count);
        sender.Forget(2);
        Send(1, 12);
        Send(2, 12);
        sender.Publish(1, true, TimeSpan.FromSeconds(13), default, frames.Add);
        Assert.Equal(5, frames.Count);
        Assert.True(OcWorldState.TryRead(frames.Last(), out _, out var cleared));
        Assert.Equal(default, cleared);
        sender.Reset();
        Send(2, 0);
        Assert.Equal(6, frames.Count);
    }
}
