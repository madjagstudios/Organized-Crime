using System.Reflection;

namespace OrganizedCrime.Runtime.Native;

// Expectations are literal metadata, never inferred from the installed member at load.
// Types describe the CLR interop surface (including wrapper arrays/delegates), not game IL.
public abstract record NativeContract(string Consumer)
{
    public const BindingFlags PublicMembers = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.FlattenHierarchy;
    public const BindingFlags AllMembers = PublicMembers | BindingFlags.NonPublic;
    public BindingFlags LookupFlags { get; init; } = PublicMembers;
    public bool MustBeDeclaredOnType { get; init; }
}

public sealed record NativeMethodContract(string Consumer, Type DeclaringType, string Name, Type[] Parameters,
    Type Returns, bool IsStatic, bool MustBeUniqueOverload) : NativeContract(Consumer)
{
    public Type[] GenericArguments { get; init; } = Type.EmptyTypes;
}

public sealed record NativePropertyContract(string Consumer, Type DeclaringType, string Name, Type PropertyType,
    bool NeedsGet, bool NeedsSet, bool IsStatic) : NativeContract(Consumer)
{
    public Type[] IndexParameters { get; init; } = Type.EmptyTypes;
    public bool ForbidsGet { get; init; }
    public bool ForbidsSet { get; init; }
}

public sealed record NativeFieldContract(string Consumer, Type DeclaringType, string Name, Type FieldType,
    bool IsStatic) : NativeContract(Consumer);
public sealed record NativeConstantContract(string Consumer, Type DeclaringType, string Name, Type FieldType,
    object? Value) : NativeContract(Consumer);
public sealed record NativeEnumContract(string Consumer, Type EnumType,
    IReadOnlyDictionary<string, long> Members) : NativeContract(Consumer);
public sealed record NativeTypeNameContract(string Consumer, string AssemblyQualifiedOrFullName) : NativeContract(Consumer);

// Extra shapes preserve pins which assert inheritance, static classes, constructors,
// negative assignability and absent members, beyond the Task 11 interface sketch.
public sealed record NativeConstructorContract(string Consumer, Type DeclaringType, Type[] Parameters) : NativeContract(Consumer);
public sealed record NativeTypeShapeContract(string Consumer, Type Type, Type? BaseType,
    bool IsAbstract, bool IsSealed, bool IsEnum) : NativeContract(Consumer);
public sealed record NativeAssignableContract(string Consumer, Type BaseType, Type Type, bool Expected) : NativeContract(Consumer);
public sealed record NativeMissingMemberContract(string Consumer, Type DeclaringType, string Name,
    MemberTypes Kind) : NativeContract(Consumer);

// Retain dependency identity and managed forwarding pins without invoking any code.
public sealed record NativeAssemblyVersionContract(string Consumer, Type AssemblyType, Version Version,
    string? InformationalVersionPrefix = null) : NativeContract(Consumer)
{
    public string? AlternateInformationalVersionPrefix { get; init; }
}
public sealed record NativeFirstCallContract(string Consumer, NativeMethodContract Method,
    NativeMethodContract Target, byte? PrecedingOpcode = null) : NativeContract(Consumer);

// Delay each consumer's type resolution until inside the verifier's exception boundary.
public sealed record NativeContractSet(string Consumer, Func<IEnumerable<NativeContract>> Read)
{
    public string? SourcePath { get; init; }
}
public sealed record NativeContractReport(int OkCount, IReadOnlyList<string> Warnings);
