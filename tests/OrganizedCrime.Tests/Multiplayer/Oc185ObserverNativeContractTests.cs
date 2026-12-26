using Il2CppFishNet.Observing;
using OrganizedCrime.Runtime.Multiplayer;
using Xunit;

namespace OrganizedCrime.Tests.Multiplayer;

public sealed class Oc185ObserverNativeContractTests
{
    [Theory]
    [InlineData("ConditionMet")]
    [InlineData("Clone")]
    [InlineData("GetConditionType")]
    [InlineData("Initialize")]
    [InlineData("Deinitialize")]
    public void Oc185_injected_methods_override_the_native_virtual_slot(string name)
    {
        var native = typeof(ObserverCondition).GetMethod(name)!;
        var injected = typeof(OcPeerReadyCondition).GetMethod(name)!;
        Assert.True(native.IsVirtual);
        Assert.Equal(native, injected.GetBaseDefinition());
        if (name == "ConditionMet")
        {
            Assert.True(native.GetParameters()[2].IsOut);
            Assert.True(injected.GetParameters()[2].IsOut);
        }
    }

    [Fact]
    public void Oc185_startup_probe_uses_separate_base_wrapper_and_checks_callback_and_out_flag()
    {
        var source = CompositionAssertions.ReadProductionSource("tools", "OrganizedCrime", "Runtime",
            "Multiplayer", "OcPeerObserverHold.cs");
        var probe = CompositionAssertions.Slice(source, "internal static bool RegisterAndSelfTest()", "internal static void AttachBeforeSpawn(");
        Oc185WarehouseCharacterizationTests.Ordered(probe, "ClassInjector.RegisterTypeInIl2Cpp<OcPeerReadyCondition>()",
            "OcPeerReadyCondition.Create(OcPeerHoldStartup.Admission)",
            "new ObserverCondition(condition.Pointer)", "native.ConditionMet(null!, false, out var notProcessed)",
            "!result && !notProcessed && condition.DispatchCount() == 1 && native.GetIsEnabled()",
            "UnityEngine.Object.Destroy(condition)");
        Assert.DoesNotContain("condition.ConditionMet(", probe);
    }
}
