using OrganizedCrime.Runtime.Native;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class NativeStoryContractTests
{
    public static IEnumerable<object[]> Consumers() => typeof(NativeStoryContracts).GetMethods()
        .Where(method => method.IsStatic && method.ReturnType == typeof(IReadOnlyList<NativeContract>))
        .Select(method => new object[] { method.Name });

    [Theory]
    [MemberData(nameof(Consumers))]
    public void OC_156_story_consumer_declares_exact_referenced_metadata(string consumer)
    {
        var declarations = (IReadOnlyList<NativeContract>)typeof(NativeStoryContracts).GetMethod(consumer)!.Invoke(null, null)!;
        Assert.NotEmpty(declarations);
        var report = NativeContractCheck.Verify(declarations);
        Assert.True(report.Warnings.Count == 0, string.Join(Environment.NewLine, report.Warnings));
        Assert.Equal(declarations.Count, report.OkCount);
    }
    [Fact]
    public void OC_156_phone_proof_fixture_retains_its_exact_native_shape()
    {
        const string c = "OcPhoneCallDefinition proof fixture";
        var contracts = new NativeContract[]
        {
            new NativeConstructorContract(c, typeof(OrganizedCrime.PhoneCallProof.OcPhoneCallDefinition), new[] { typeof(string), typeof(string[]) }),
            new NativeTypeShapeContract(c, typeof(OrganizedCrime.PhoneCallProof.OcPhoneCallDefinition), typeof(S1API.PhoneCalls.PhoneCallDefinition), false, true, false),
            new NativePropertyContract(c, typeof(OrganizedCrime.PhoneCallProof.OcPhoneCallDefinition), "Data", typeof(Il2CppScheduleOne.ScriptableObjects.PhoneCallData), true, false, false),
            new NativeTypeShapeContract(c, typeof(S1API.PhoneCalls.PhoneCallDefinition), typeof(object), true, false, false),
        };
        Assert.Empty(NativeContractCheck.Verify(contracts).Warnings);
    }
    [Fact]
    public void OC_156_old_public_native_pins_reject_private_member_drift()
    {
        var raid = NativeStoryContracts.Il2CppChapter3RaidWorld();
        var slots = Assert.Single(raid.OfType<NativePropertyContract>(), c => c.DeclaringType == typeof(S1API.Storages.StorageInstance) && c.Name == "Slots");
        var quality = Assert.Single(raid.OfType<NativePropertyContract>(), c => c.DeclaringType == typeof(S1API.Products.ProductInstance) && c.Name == "Quality");
        var fromGameObject = Assert.Single(raid.OfType<NativeMethodContract>(), c => c.DeclaringType == typeof(S1API.Storages.StorageInstance) && c.Name == "FromGameObject");
        foreach (var contract in raid.Concat(NativeStoryContracts.Release1ProtectionGatePatch())
            .Where(c => c is NativeMethodContract or NativePropertyContract))
            Assert.False(contract.LookupFlags.HasFlag(System.Reflection.BindingFlags.NonPublic));
        Assert.False(quality.LookupFlags.HasFlag(System.Reflection.BindingFlags.NonPublic));
        var report = NativeContractCheck.Verify(new NativeContract[]
        {
            slots with { DeclaringType = typeof(PrivateNativeSurface) },
            fromGameObject with { DeclaringType = typeof(PrivateNativeSurface) },
        });
        Assert.Equal(2, report.Warnings.Count);
        Assert.All(report.Warnings, warning => Assert.Contains("found 0", warning));
    }

    [Fact]
    public void OC_156_native_supplements_have_separate_noninlineable_consumer_boundaries()
    {
        var provider = typeof(NativeStoryContracts);
        foreach (var factory in provider.GetMethods().Where(m => m.IsStatic && m.ReturnType == typeof(IReadOnlyList<NativeContract>)))
        {
            Assert.True(factory.GetMethodImplementationFlags().HasFlag(System.Reflection.MethodImplAttributes.NoInlining));
            foreach (var called in Calls(factory).Where(m => m.DeclaringType == provider && m.Name.StartsWith("Supplement", StringComparison.Ordinal)))
                Assert.Equal("Supplement" + factory.Name, called.Name);
        }
        var supplements = provider.GetMethods(System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)
            .Where(m => m.Name.StartsWith("Supplement", StringComparison.Ordinal)).ToArray();
        Assert.Equal(14, supplements.Length);
        var machines = new HashSet<Type>();
        foreach (var supplement in supplements)
        {
            Assert.True(supplement.GetMethodImplementationFlags().HasFlag(System.Reflection.MethodImplAttributes.NoInlining));
            var machine = supplement.GetCustomAttributesData().Single(a => a.AttributeType == typeof(System.Runtime.CompilerServices.IteratorStateMachineAttribute));
            var stateMachine = (Type)machine.ConstructorArguments[0].Value!;
            Assert.True(machines.Add(stateMachine));
            var moveNext = stateMachine.GetMethod("MoveNext", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance)!;
            Assert.All(Calls(moveNext).Where(m => m.DeclaringType == provider), m => Assert.Equal("Method", m.Name));
            Assert.DoesNotContain(Calls(supplement), m => m.DeclaringType == provider && m.Name.StartsWith("Supplement", StringComparison.Ordinal));
        }
        var helper = provider.GetMethod("Method", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Static)!;
        var referencedNamespaces = MetadataOperands(helper).Select(m => m is Type type ? type.Namespace : m.DeclaringType?.Namespace);
        Assert.DoesNotContain(referencedNamespaces, ns => ns?.StartsWith("Il2Cpp", StringComparison.Ordinal) == true ||
            ns?.StartsWith("S1API", StringComparison.Ordinal) == true || ns?.StartsWith("UnityEngine", StringComparison.Ordinal) == true);
    }

    private static IEnumerable<System.Reflection.MethodBase> Calls(System.Reflection.MethodInfo method) => MetadataOperands(method).OfType<System.Reflection.MethodBase>();

    private static IEnumerable<System.Reflection.MemberInfo> MetadataOperands(System.Reflection.MethodInfo method)
    {
        var opcodes = typeof(System.Reflection.Emit.OpCodes).GetFields(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static)
            .Where(f => f.FieldType == typeof(System.Reflection.Emit.OpCode)).Select(f => (System.Reflection.Emit.OpCode)f.GetValue(null)!).ToDictionary(op => op.Value);
        var il = method.GetMethodBody()!.GetILAsByteArray()!;
        for (var offset = 0; offset < il.Length;)
        {
            short code = il[offset++];
            if (code == 0xfe) code = (short)(0xfe00 | il[offset++]);
            var opcode = opcodes[code];
            if (opcode.OperandType is System.Reflection.Emit.OperandType.InlineMethod or System.Reflection.Emit.OperandType.InlineField or System.Reflection.Emit.OperandType.InlineType or System.Reflection.Emit.OperandType.InlineTok)
                yield return method.Module.ResolveMember(BitConverter.ToInt32(il, offset))!;
            offset += opcode.OperandType switch
            {
                System.Reflection.Emit.OperandType.InlineNone => 0,
                System.Reflection.Emit.OperandType.ShortInlineBrTarget or System.Reflection.Emit.OperandType.ShortInlineI or System.Reflection.Emit.OperandType.ShortInlineVar => 1,
                System.Reflection.Emit.OperandType.InlineVar => 2,
                System.Reflection.Emit.OperandType.InlineI8 or System.Reflection.Emit.OperandType.InlineR => 8,
                System.Reflection.Emit.OperandType.InlineSwitch => 4 + BitConverter.ToInt32(il, offset) * 4,
                _ => 4,
            };
        }
    }

    private sealed class PrivateNativeSurface
    {
        private S1API.Items.ItemSlotInstance[] Slots => Array.Empty<S1API.Items.ItemSlotInstance>();
        private static S1API.Storages.StorageInstance FromGameObject(UnityEngine.GameObject value) => null!;
    }
}
