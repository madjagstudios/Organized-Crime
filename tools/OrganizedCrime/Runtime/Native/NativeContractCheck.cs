using System.Reflection;

namespace OrganizedCrime.Runtime.Native;

/// <summary>Metadata-only verification. Never calls a native member or reads its value.</summary>
public static class NativeContractCheck
{
    public static NativeContractReport Verify(IEnumerable<NativeContract> all) =>
        VerifySets(new[] { new NativeContractSet("catalog", () => all) });

    public static NativeContractReport VerifySets(IEnumerable<NativeContractSet> sets)
    {
        var ok = 0;
        var warnings = new List<string>();
        try
        {
            foreach (var set in sets)
            {
                try
                {
                    foreach (var contract in set.Read())
                    {
                        string? mismatch;
                        try { mismatch = Mismatch(contract); }
                        catch (Exception ex) { mismatch = $"metadata read failed ({ex.GetType().Name}: {ex.Message})"; }
                        if (mismatch is null) ok++;
                        else warnings.Add($"native contract: {contract.Consumer} / {Describe(contract)}: {mismatch}");
                    }
                }
                catch (Exception ex)
                {
                    warnings.Add($"native contract: {set.Consumer} / declarations: {ex.GetType().Name}: {ex.Message}");
                }
            }
        }
        catch (Exception ex)
        {
            warnings.Add($"native contract: catalog / enumeration: {ex.GetType().Name}: {ex.Message}");
        }
        return new NativeContractReport(ok, warnings.AsReadOnly());
    }

    private static string? Mismatch(NativeContract contract) => contract switch
    {
        NativeMethodContract method => MethodMismatch(method),
        NativePropertyContract property => PropertyMismatch(property),
        NativeFieldContract field => FieldMismatch(field),
        NativeConstantContract constant => ConstantMismatch(constant),
        NativeEnumContract enumeration => EnumMismatch(enumeration),
        NativeTypeNameContract name => TypeNameMismatch(name),
        NativeConstructorContract constructor => constructor.DeclaringType.GetConstructors(constructor.LookupFlags)
            .Count(c => ParametersMatch(c.GetParameters(), constructor.Parameters)) == 1 ? null : "exact constructor missing or ambiguous",
        NativeTypeShapeContract shape => shape.Type.BaseType == shape.BaseType && shape.Type.IsAbstract == shape.IsAbstract &&
            shape.Type.IsSealed == shape.IsSealed && shape.Type.IsEnum == shape.IsEnum ? null :
            $"expected base={shape.BaseType}, abstract={shape.IsAbstract}, sealed={shape.IsSealed}, enum={shape.IsEnum}",
        NativeAssignableContract assignable => assignable.BaseType.IsAssignableFrom(assignable.Type) == assignable.Expected
            ? null : $"expected assignable to {assignable.BaseType} = {assignable.Expected}",
        NativeMissingMemberContract absent => absent.DeclaringType.GetMember(absent.Name, absent.Kind, absent.LookupFlags).Length == 0
            ? null : $"expected absent {absent.Kind}",
        NativeAssemblyVersionContract assembly => NativeMetadataEvidenceCheck.AssemblyVersion(assembly),
        NativeFirstCallContract forwarding => NativeMetadataEvidenceCheck.FirstCall(forwarding),
        _ => "unsupported declaration kind",
    };

    private static string? MethodMismatch(NativeMethodContract contract)
    {
        var named = contract.DeclaringType.GetMethods(contract.LookupFlags).Where(m => m.Name == contract.Name).ToArray();
        if (contract.MustBeUniqueOverload && named.Length != 1)
            return $"expected one named overload, found {named.Length}";
        var candidates = new List<MethodInfo>();
        foreach (var candidate in named)
        {
            MethodInfo resolved = candidate;
            if (contract.GenericArguments.Length != 0)
            {
                if (!candidate.IsGenericMethodDefinition || candidate.GetGenericArguments().Length != contract.GenericArguments.Length) continue;
                try { resolved = candidate.MakeGenericMethod(contract.GenericArguments); }
                catch (ArgumentException) { continue; }
            }
            else if (candidate.IsGenericMethod) continue;
            if (ParametersMatch(resolved.GetParameters(), contract.Parameters)) candidates.Add(resolved);
        }
        if (candidates.Count != 1)
            return $"expected exact parameters ({string.Join(", ", contract.Parameters.Select(t => t.ToString()))}), found {candidates.Count} matching overloads";
        var method = candidates[0];
        if (contract.MustBeDeclaredOnType && method.DeclaringType != contract.DeclaringType)
            return $"declared on {method.DeclaringType}, expected {contract.DeclaringType}";
        if (method.ReturnType != contract.Returns) return $"return {method.ReturnType}, expected {contract.Returns}";
        return method.IsStatic == contract.IsStatic ? null : $"static={method.IsStatic}, expected {contract.IsStatic}";
    }

    private static string? PropertyMismatch(NativePropertyContract contract)
    {
        var candidates = contract.DeclaringType.GetProperties(contract.LookupFlags)
            .Where(p => p.Name == contract.Name && ParametersMatch(p.GetIndexParameters(), contract.IndexParameters)).ToArray();
        if (candidates.Length != 1) return $"expected one property with exact index parameters, found {candidates.Length}";
        var property = candidates[0];
        if (contract.MustBeDeclaredOnType && property.DeclaringType != contract.DeclaringType)
            return $"declared on {property.DeclaringType}, expected {contract.DeclaringType}";
        if (property.PropertyType != contract.PropertyType) return $"property type {property.PropertyType}, expected {contract.PropertyType}";
        if (contract.ForbidsGet && property.GetGetMethod(true) is not null) return "getter must be absent";
        if (contract.ForbidsSet && property.GetSetMethod(true) is not null) return "setter must be absent";
        var nonPublic = (contract.LookupFlags & BindingFlags.NonPublic) != 0;
        var getter = property.GetGetMethod(nonPublic);
        var setter = property.GetSetMethod(nonPublic);
        if (contract.NeedsGet && getter is null) return "required getter missing or inaccessible";
        if (contract.NeedsSet && setter is null) return "required setter missing or inaccessible";
        var accessors = new[] { getter, setter }.Where(a => a is not null).ToArray();
        return accessors.Length > 0 && accessors.All(a => a!.IsStatic == contract.IsStatic)
            ? null : $"accessor static shape differs; expected static={contract.IsStatic}";
    }

    private static string? FieldMismatch(NativeFieldContract contract)
    {
        var fields = contract.DeclaringType.GetFields(contract.LookupFlags).Where(f => f.Name == contract.Name).ToArray();
        if (fields.Length != 1) return $"expected one field, found {fields.Length}";
        var field = fields[0];
        if (contract.MustBeDeclaredOnType && field.DeclaringType != contract.DeclaringType)
            return $"declared on {field.DeclaringType}, expected {contract.DeclaringType}";
        if (field.FieldType != contract.FieldType) return $"field type {field.FieldType}, expected {contract.FieldType}";
        return field.IsStatic == contract.IsStatic ? null : $"static={field.IsStatic}, expected {contract.IsStatic}";
    }

    private static string? EnumMismatch(NativeEnumContract contract)
    {
        if (!contract.EnumType.IsEnum) return "expected enum";
        var names = Enum.GetNames(contract.EnumType);
        if (!names.OrderBy(n => n, StringComparer.Ordinal).SequenceEqual(contract.Members.Keys.OrderBy(n => n, StringComparer.Ordinal)))
            return $"enum names differ; actual [{string.Join(", ", names)}], expected [{string.Join(", ", contract.Members.Keys)}]";
        foreach (var entry in contract.Members)
        {
            var value = Convert.ToInt64(Enum.Parse(contract.EnumType, entry.Key), System.Globalization.CultureInfo.InvariantCulture);
            if (value != entry.Value) return $"enum {entry.Key}={value}, expected {entry.Value}";
        }
        return null;
    }

    private static string? ConstantMismatch(NativeConstantContract contract)
    {
        var mismatch = FieldMismatch(new NativeFieldContract(contract.Consumer, contract.DeclaringType,
            contract.Name, contract.FieldType, true)
        { LookupFlags = contract.LookupFlags, MustBeDeclaredOnType = contract.MustBeDeclaredOnType });
        if (mismatch is not null) return mismatch;
        var field = contract.DeclaringType.GetField(contract.Name, contract.LookupFlags)!;
        if (!field.IsLiteral) return "expected literal constant";
        var value = field.GetRawConstantValue();
        return Equals(value, contract.Value) ? null : $"constant {value}, expected {contract.Value}";
    }

    private static string? TypeNameMismatch(NativeTypeNameContract contract)
    {
        // Full names must resolve uniquely among already loaded assemblies. Qualified
        // names use the CLR resolver. Neither path creates an instance or invokes a member.
        var name = contract.AssemblyQualifiedOrFullName;
        if (name.Contains(',')) return Type.GetType(name, throwOnError: false) is not null ? null : $"type not found: {name}";
        var count = AppDomain.CurrentDomain.GetAssemblies().Count(a => a.GetType(name, throwOnError: false) is not null);
        return count == 1 ? null : $"expected one loaded type named {name}, found {count}";
    }

    private static bool ParametersMatch(ParameterInfo[] actual, Type[] expected) =>
        actual.Select(p => p.ParameterType).SequenceEqual(expected);

    private static string Describe(NativeContract contract) => contract switch
    {
        NativeMethodContract c => $"{c.DeclaringType.FullName}.{c.Name}",
        NativePropertyContract c => $"{c.DeclaringType.FullName}.{c.Name}",
        NativeFieldContract c => $"{c.DeclaringType.FullName}.{c.Name}",
        NativeConstantContract c => $"{c.DeclaringType.FullName}.{c.Name}",
        NativeEnumContract c => c.EnumType.FullName ?? c.EnumType.Name,
        NativeTypeNameContract c => c.AssemblyQualifiedOrFullName,
        NativeConstructorContract c => $"{c.DeclaringType.FullName}..ctor",
        NativeTypeShapeContract c => c.Type.FullName ?? c.Type.Name,
        NativeAssignableContract c => c.Type.FullName ?? c.Type.Name,
        NativeMissingMemberContract c => $"{c.DeclaringType.FullName}.{c.Name}",
        NativeAssemblyVersionContract c => c.AssemblyType.Assembly.GetName().Name ?? "assembly",
        NativeFirstCallContract c => $"{c.Method.DeclaringType.FullName}.{c.Method.Name} forwarding",
        _ => contract.GetType().Name,
    };
}
