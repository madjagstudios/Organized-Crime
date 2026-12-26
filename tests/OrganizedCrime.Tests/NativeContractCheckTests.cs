using System.Reflection;
using OrganizedCrime.Runtime.Native;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class NativeContractCheckTests
{
    private const string Consumer = "OC-156 planted consumer";
    private static NativeMethodContract Method(string name = "Read") =>
        new(Consumer, typeof(Surface), name, new[] { typeof(int) }, typeof(string), false, false);

    [Fact]
    public void Oc156_full_shapes_verify_without_invoking_members()
    {
        var contracts = new NativeContract[]
        {
            Method(),
            new NativeMethodContract(Consumer, typeof(Surface), "StaticRead", Type.EmptyTypes, typeof(bool), true, true),
            new NativePropertyContract(Consumer, typeof(Surface), "Value", typeof(int), true, true, false),
            new NativePropertyContract(Consumer, typeof(Surface), "ReadOnly", typeof(string), true, false, true),
            new NativeFieldContract(Consumer, typeof(Surface), "Number", typeof(long), false),
            new NativeEnumContract(Consumer, typeof(Level), new Dictionary<string, long> { ["Off"] = 0, ["On"] = 3 }),
            new NativeTypeNameContract(Consumer, typeof(Surface).AssemblyQualifiedName!),
            new NativeTypeShapeContract(Consumer, typeof(Surface), typeof(object), false, false, false),
            new NativeAssignableContract(Consumer, typeof(object), typeof(Surface), true),
            new NativeMissingMemberContract(Consumer, typeof(Surface), "Missing", MemberTypes.Property),
            new NativeConstructorContract(Consumer, typeof(Surface), Type.EmptyTypes),
        };
        var result = NativeContractCheck.Verify(contracts);
        Assert.Empty(result.Warnings);
        Assert.Equal(contracts.Length, result.OkCount);
    }

    [Fact]
    public void Oc156_wrong_signature_produces_one_warning_naming_consumer_member_and_mismatch()
    {
        var report = NativeContractCheck.Verify(new[] { Method() with { Returns = typeof(int) } });
        var warning = Assert.Single(report.Warnings);
        Assert.Contains(Consumer, warning);
        Assert.Contains("Surface.Read", warning);
        Assert.Contains("return", warning);
        Assert.Contains("System.Int32", warning);
        Assert.Equal(0, report.OkCount);
    }

    [Theory]
    [InlineData("parameters")]
    [InlineData("static")]
    [InlineData("unique")]
    [InlineData("missing")]
    public void Oc156_method_shape_changes_are_rejected(string change)
    {
        var contract = change switch
        {
            "parameters" => Method() with { Parameters = new[] { typeof(long) } },
            "static" => Method() with { IsStatic = true },
            "unique" => Method() with { MustBeUniqueOverload = true },
            _ => Method("Missing"),
        };
        Assert.Single(NativeContractCheck.Verify(new[] { contract }).Warnings);
    }

    [Theory]
    [InlineData("type")]
    [InlineData("setter")]
    [InlineData("static")]
    [InlineData("private-setter")]
    public void Oc156_property_shape_changes_are_rejected(string change)
    {
        var contract = new NativePropertyContract(Consumer, typeof(Surface), "ReadOnly", typeof(string), true, false, true);
        contract = change switch
        {
            "type" => contract with { PropertyType = typeof(int) },
            "setter" => contract with { NeedsSet = true },
            "static" => contract with { IsStatic = false },
            _ => contract with { Name = "PrivateSet", NeedsSet = true, IsStatic = false },
        };
        Assert.Single(NativeContractCheck.Verify(new[] { contract }).Warnings);
    }

    [Fact]
    public void Oc156_nonpublic_lookup_must_be_explicit()
    {
        var contract = new NativePropertyContract(Consumer, typeof(Surface), "PrivateSet", typeof(string), true, true, false);
        Assert.Empty(NativeContractCheck.Verify(new[] { contract with { LookupFlags = NativeContract.AllMembers } }).Warnings);
    }

    [Fact]
    public void Oc156_get_only_pins_reject_a_new_setter_even_when_the_setter_is_private()
    {
        var contract = new NativePropertyContract(Consumer, typeof(Surface), "ReadOnly", typeof(string), true, false, true)
        { ForbidsSet = true };
        Assert.Empty(NativeContractCheck.Verify(new[] { contract }).Warnings);
        Assert.Single(NativeContractCheck.Verify(new[] { contract with { Name = "PrivateSet", IsStatic = false } }).Warnings);
    }

    [Fact]
    public void Oc156_literal_pins_check_type_value_and_literal_without_running_static_initializers()
    {
        var contract = new NativeConstantContract(Consumer, typeof(Constants), "Start", typeof(int), 2100);
        Assert.Empty(NativeContractCheck.Verify(new[] { contract }).Warnings);
        Assert.Single(NativeContractCheck.Verify(new[] { contract with { Value = 2200 } }).Warnings);
        Assert.Single(NativeContractCheck.Verify(new[] { contract with { Name = "ReadOnly" } }).Warnings);
        Assert.Single(NativeContractCheck.Verify(new[] { contract with { FieldType = typeof(long) } }).Warnings);
    }

    [Fact]
    public void Oc156_indexer_and_byref_parameters_are_exact()
    {
        var indexer = new NativePropertyContract(Consumer, typeof(Surface), "Item", typeof(string), true, false, false)
        { IndexParameters = new[] { typeof(int) } };
        var method = new NativeMethodContract(Consumer, typeof(Surface), "Ref", new[] { typeof(int).MakeByRefType() }, typeof(void), false, true);
        Assert.Empty(NativeContractCheck.Verify(new NativeContract[] { indexer, method }).Warnings);
        Assert.Single(NativeContractCheck.Verify(new[] { indexer with { IndexParameters = Type.EmptyTypes } }).Warnings);
        Assert.Single(NativeContractCheck.Verify(new[] { method with { Parameters = new[] { typeof(int) } } }).Warnings);
    }

    [Fact]
    public void Oc156_closed_generic_method_is_resolved_by_arity_and_exact_types()
    {
        var method = new NativeMethodContract(Consumer, typeof(Surface), "Identity", new[] { typeof(string) }, typeof(string), false, false)
        { GenericArguments = new[] { typeof(string) } };
        Assert.Empty(NativeContractCheck.Verify(new[] { method }).Warnings);
        Assert.Single(NativeContractCheck.Verify(new[] { method with { GenericArguments = Type.EmptyTypes } }).Warnings);
    }

    [Fact]
    public void Oc156_field_type_static_and_enum_complete_names_and_values_are_checked()
    {
        var contracts = new NativeContract[]
        {
            new NativeFieldContract(Consumer, typeof(Surface), "Number", typeof(int), false),
            new NativeFieldContract(Consumer, typeof(Surface), "Number", typeof(long), true),
            new NativeEnumContract(Consumer, typeof(Level), new Dictionary<string, long> { ["Off"] = 0 }),
            new NativeEnumContract(Consumer, typeof(Level), new Dictionary<string, long> { ["Off"] = 0, ["On"] = 2 }),
            new NativeEnumContract(Consumer, typeof(int), new Dictionary<string, long>()),
        };
        Assert.Equal(contracts.Length, NativeContractCheck.Verify(contracts).Warnings.Count);
    }

    [Fact]
    public void Oc156_type_and_negative_relationship_pins_detect_drift()
    {
        var contracts = new NativeContract[]
        {
            new NativeTypeNameContract(Consumer, "OC156.Does.Not.Exist"),
            new NativeTypeShapeContract(Consumer, typeof(Surface), typeof(string), true, true, true),
            new NativeAssignableContract(Consumer, typeof(object), typeof(Surface), false),
            new NativeMissingMemberContract(Consumer, typeof(Surface), "Value", MemberTypes.Property),
            new NativeConstructorContract(Consumer, typeof(Surface), new[] { typeof(int) }),
        };
        Assert.Equal(contracts.Length, NativeContractCheck.Verify(contracts).Warnings.Count);
    }

    [Fact]
    public void Oc156_inherited_members_can_be_allowed_or_required_on_exact_owner()
    {
        var contract = Method() with { DeclaringType = typeof(Derived) };
        Assert.Empty(NativeContractCheck.Verify(new[] { contract }).Warnings);
        Assert.Single(NativeContractCheck.Verify(new[] { contract with { MustBeDeclaredOnType = true } }).Warnings);
    }

    [Fact]
    public void Oc156_declaration_failure_does_not_skip_other_consumers_or_throw()
    {
        var reports = NativeContractCheck.VerifySets(new[]
        {
            new NativeContractSet("broken", () => throw new TypeLoadException("missing interop")),
            new NativeContractSet(Consumer, () => new[] { Method() }),
        });
        Assert.Equal(1, reports.OkCount);
        Assert.Contains("broken", Assert.Single(reports.Warnings));
    }

    [Fact]
    public void Oc156_lazy_enumeration_failure_is_reported_and_other_sets_continue()
    {
        static IEnumerable<NativeContract> Broken()
        {
            yield return Method();
            throw new TypeLoadException("late failure");
        }
        var report = NativeContractCheck.VerifySets(new[]
        {
            new NativeContractSet("lazy", Broken),
            new NativeContractSet(Consumer, () => new[] { Method() }),
        });
        Assert.Equal(2, report.OkCount);
        Assert.Contains("lazy", Assert.Single(report.Warnings));
    }

    [Fact]
    public void Oc156_success_logs_exactly_one_summary_once()
    {
        var log = new List<string>();
        var warnings = new List<string>();
        var check = new NativeContractDiagnostics();
        for (var i = 0; i < 2; i++)
            check.RunOnce(() => new[] { new NativeContractSet(Consumer, () => new[] { Method() }) }, log.Add, warnings.Add);
        Assert.Equal(new[] { "native contract: 1 ok" }, log);
        Assert.Empty(warnings);
    }

    [Fact]
    public void Oc156_failure_logs_only_named_warnings_and_survives_throwing_sinks()
    {
        var log = new List<string>();
        var warnings = new List<string>();
        new NativeContractDiagnostics().RunOnce(() => new[]
        {
            new NativeContractSet(Consumer, () => new[] { Method() with { Returns = typeof(int) } }),
            new NativeContractSet("later", () => throw new TypeLoadException()),
        }, log.Add, line => { warnings.Add(line); throw new InvalidOperationException("logger"); });
        Assert.Empty(log);
        Assert.Equal(2, warnings.Count);
        Assert.Contains(Consumer, warnings[0]);
        Assert.Contains("later", warnings[1]);
    }

    [Fact]
    public void Oc156_catalog_creation_and_success_logger_failures_cannot_escape()
    {
        var warnings = new List<string>();
        new NativeContractDiagnostics().RunOnce(() => throw new TypeLoadException(), _ => { }, warnings.Add);
        Assert.Contains("catalog", Assert.Single(warnings));
        var error = Record.Exception(() => new NativeContractDiagnostics().RunOnce(
            () => Array.Empty<NativeContractSet>(), _ => throw new Exception(), _ => throw new Exception()));
        Assert.Null(error);
    }

    public enum Level { Off = 0, On = 3 }
    public class Surface
    {
        public long Number = 0;
        public string Read(int value) => throw new InvalidOperationException("must not invoke");
        public string Read(string value) => throw new InvalidOperationException("must not invoke");
        public static bool StaticRead() => throw new InvalidOperationException("must not invoke");
        public int Value { get => throw new InvalidOperationException(); set => throw new InvalidOperationException(); }
        public static string ReadOnly => throw new InvalidOperationException();
        public string PrivateSet { get; private set; } = "";
        public string this[int index] => throw new InvalidOperationException();
        public void Ref(ref int value) => throw new InvalidOperationException();
        public T Identity<T>(T value) => throw new InvalidOperationException();
    }
    public sealed class Derived : Surface { }
    public static class Constants
    {
        public const int Start = 2100;
        public static readonly int ReadOnly = 2100;
        static Constants() => throw new InvalidOperationException("metadata must not initialize this type");
    }
}
