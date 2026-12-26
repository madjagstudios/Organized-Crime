using System.Reflection;
using OrganizedCrime.Model;
using OrganizedCrime.Persistence;
using OrganizedCrime.Runtime;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class Oc157WorldAndVariantCharacterizationTests
{
    [Theory]
    [InlineData("Chapter3CashServiceTests")]
    [InlineData("Chapter3ShutdownServiceTests")]
    [InlineData("Chapter3StorageServiceTests")]
    public void Oc157_serializing_repository_keeps_json_writes_and_round_trip(string owner)
    {
        var type = GetType().Assembly.GetType("OrganizedCrime.Tests." + owner + "+Repository")
            ?? GetType().Assembly.GetType("OrganizedCrime.Tests.TestKit.FakeSerializingChapter3Repository");
        var repository = (IChapter3Repository)Activator.CreateInstance(type!, true)!;
        Assert.Equal(Chapter3StoreLoadStatus.Empty, repository.Load().Status);
        var state = new Chapter3State("player", Chapter3Phase.Active, 0, 0, 0);
        Assert.True(repository.Update(state).Succeeded);
        Assert.Equal(1, type!.GetField("Writes", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(repository));
        var json = (string)type.GetField("Json", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(repository)!;
        Assert.True(Chapter3SaveCodec.TrySerialize(state, out var expected, out _)); Assert.Equal(expected, json);
        Assert.Equal(Chapter3StoreLoadStatus.Loaded, repository.Load().Status);
        Assert.Equal(state.PlayerId, repository.Load().Envelope!.State!.PlayerId);
        Assert.True(repository.Update(null).Succeeded);
        Assert.Equal(2, type.GetField("Writes", BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(repository));
    }

    [Theory]
    [InlineData("Production")]
    [InlineData("Mission")]
    [InlineData("Chief")]
    [InlineData("Full")]
    public void Oc157_shared_world_stubs_keep_their_narrow_override_and_throwing_surfaces(string kind)
    {
        object world = kind switch { "Production" => new ProductionProbe(), "Mission" => new MissionProbe(), "Chief" => new TestKit.FakeUnsupportedChiefWorld(), _ => new FullProbe() };
        foreach (var method in world.GetType().GetInterfaces().SelectMany(i => i.GetMethods()).DistinctBy(m => m.ToString()))
        {
            var args = method.GetParameters().Select(p =>
            {
                var t = p.ParameterType.IsByRef ? p.ParameterType.GetElementType()! : p.ParameterType;
                return t.IsValueType ? Activator.CreateInstance(t) : null;
            }).ToArray();
            if (method.Name == "TryReadProductionActivity")
            {
                Assert.Equal(Release1SmallCourtesyWorldReadStatus.Ready, method.Invoke(world, args));
                Assert.Equal(Release1ProductionActivitySnapshot.Empty, args[0]);
            }
            else
            {
                var exception = Assert.Throws<TargetInvocationException>(() => method.Invoke(world, args));
                Assert.IsType<NotSupportedException>(exception.InnerException);
            }
        }
    }

    private sealed class ProductionProbe : Release1ProductionOnlyWorld
    {
        public override Release1SmallCourtesyWorldReadStatus TryReadProductionActivity(out Release1ProductionActivitySnapshot activity)
        { activity = Release1ProductionActivitySnapshot.Empty; return Release1SmallCourtesyWorldReadStatus.Ready; }
    }
    private sealed class MissionProbe : Release1ProductionMissionWorldStub
    {
        public override Release1SmallCourtesyWorldReadStatus TryReadProductionActivity(out Release1ProductionActivitySnapshot activity)
        { activity = Release1ProductionActivitySnapshot.Empty; return Release1SmallCourtesyWorldReadStatus.Ready; }
    }
    private sealed class FullProbe : Release1FullWorldStub
    {
        public override Release1SmallCourtesyWorldReadStatus TryReadProductionActivity(out Release1ProductionActivitySnapshot activity)
        { activity = Release1ProductionActivitySnapshot.Empty; return Release1SmallCourtesyWorldReadStatus.Ready; }
    }
}
