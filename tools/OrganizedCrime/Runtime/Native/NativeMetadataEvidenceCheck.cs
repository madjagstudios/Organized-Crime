using System.Reflection;
using System.Reflection.Emit;

namespace OrganizedCrime.Runtime.Native;

internal static class NativeMetadataEvidenceCheck
{
    internal static string? AssemblyVersion(NativeAssemblyVersionContract contract)
    {
        var assembly = contract.AssemblyType.Assembly;
        if (assembly.GetName().Version != contract.Version) return $"expected assembly version {contract.Version}";
        if (contract.InformationalVersionPrefix is null) return null;
        // Read attribute metadata, without instantiating even a managed attribute.
        var attribute = assembly.GetCustomAttributesData().SingleOrDefault(a =>
            a.AttributeType == typeof(AssemblyInformationalVersionAttribute));
        var version = attribute?.ConstructorArguments.FirstOrDefault().Value as string;
        if (version?.StartsWith(contract.InformationalVersionPrefix, StringComparison.Ordinal) == true)
            return null;
        var alternative = contract.AlternateInformationalVersionPrefix;
        if (string.IsNullOrWhiteSpace(alternative))
            return $"expected informational version prefix {contract.InformationalVersionPrefix}";
        return version?.StartsWith(alternative, StringComparison.Ordinal) == true
            ? null : $"expected informational version prefix {contract.InformationalVersionPrefix} or {alternative}";
    }

    internal static string? FirstCall(NativeFirstCallContract contract)
    {
        var shapes = NativeContractCheck.Verify(new NativeContract[] { contract.Method, contract.Target });
        if (shapes.Warnings.Count != 0) return string.Join("; ", shapes.Warnings);
        var source = contract.Method.DeclaringType.GetMethods(contract.Method.LookupFlags).Single(m =>
            m.Name == contract.Method.Name && !m.IsGenericMethod &&
            m.GetParameters().Select(p => p.ParameterType).SequenceEqual(contract.Method.Parameters));
        var il = source.GetMethodBody()?.GetILAsByteArray();
        if (il is null) return "managed forwarding body unavailable";
        short? previous = null;
        for (var offset = 0; offset < il.Length;)
        {
            short code = il[offset++];
            if (code == 0xfe) code = (short)(0xfe00 | il[offset++]);
            var opcode = Opcodes[code];
            if (opcode == OpCodes.Callvirt)
            {
                var called = source.Module.ResolveMethod(BitConverter.ToInt32(il, offset),
                    source.DeclaringType?.GenericTypeArguments, null) as MethodInfo;
                var target = contract.Target;
                if (called is null || called.DeclaringType != target.DeclaringType || called.Name != target.Name ||
                    called.ReturnType != target.Returns || called.IsStatic != target.IsStatic ||
                    !called.GetParameters().Select(p => p.ParameterType).SequenceEqual(target.Parameters))
                    return $"first callvirt target differs from {target.DeclaringType.FullName}.{target.Name}";
                return contract.PrecedingOpcode is null || previous == contract.PrecedingOpcode
                    ? null : $"expected preceding opcode 0x{contract.PrecedingOpcode:x2}";
            }
            previous = code;
            offset += opcode.OperandType switch
            {
                OperandType.InlineNone => 0,
                OperandType.ShortInlineBrTarget or OperandType.ShortInlineI or OperandType.ShortInlineVar => 1,
                OperandType.InlineVar => 2,
                OperandType.InlineI8 or OperandType.InlineR => 8,
                OperandType.InlineSwitch => 4 + checked(BitConverter.ToInt32(il, offset) * 4),
                _ => 4,
            };
        }
        return "first callvirt missing";
    }

    private static readonly IReadOnlyDictionary<short, OpCode> Opcodes = typeof(OpCodes)
        .GetFields(BindingFlags.Public | BindingFlags.Static)
        .Where(f => f.FieldType == typeof(OpCode)).Select(f => (OpCode)f.GetValue(null)!)
        .ToDictionary(op => op.Value);
}
