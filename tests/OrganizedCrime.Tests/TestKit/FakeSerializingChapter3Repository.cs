using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using Xunit;
using OrganizedCrime.Runtime;
using OrganizedCrime.Runtime.Release1.World;

namespace OrganizedCrime.Tests.TestKit;

internal sealed class FakeSerializingChapter3Repository : IChapter3Repository, IChapter3SaveFolderBoundRepository
{
    public string BoundSaveFolder => System.IO.Path.GetFullPath(System.IO.Path.GetTempPath());
    internal string? Json;
    internal int Writes;
    public Chapter3StoreLoadResult Load()
    {
        if (Json is null) return new(true, Chapter3StoreLoadStatus.Empty, Chapter3SaveEnvelope.CreateEmpty(), Chapter3StoreFailureReason.None, "");
        Assert.True(Chapter3SaveCodec.TryDeserialize(Json, out var loaded, out var read), read.Message);
        return new(true, Chapter3StoreLoadStatus.Loaded, loaded, Chapter3StoreFailureReason.None, "");
    }
    public Chapter3StoreUpdateResult Update(Chapter3State? state)
    {
        Writes++; Assert.True(Chapter3SaveCodec.TrySerialize(state, out var json, out var write), write.Message); Json = json;
        return new(true, Chapter3StoreUpdateStatus.Updated, null, Chapter3StoreFailureReason.None, "");
    }
}
