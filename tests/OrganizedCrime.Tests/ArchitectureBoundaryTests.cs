using System.Text.RegularExpressions;
using Xunit;

namespace OrganizedCrime.Tests;

/// <summary>
/// Refactor rule: Model, Persistence and Core stay engine-free and never depend on Runtime.
/// Engine-bound helpers live in Runtime/Platform. Comment lines are ignored.
/// </summary>
public sealed class ArchitectureBoundaryTests
{
    private static readonly string[] PureFolders = { "Model", "Persistence", "Core" };

    private const string ForbiddenNamespace =
        @"(?:OrganizedCrime\.Runtime|UnityEngine|S1API|Il2Cpp\w*|MelonLoader|HarmonyLib|Harmony|FishNet)";

    internal static readonly Regex Forbidden = new(
        @"^\s*(?:global\s+)?using\s+(?:static\s+|@?\w+\s*=\s*)?(?:global::)?" +
        ForbiddenNamespace + @"(?=\s*[.;])" +
        @"|(?<![\w.])(?:global::)?" + ForbiddenNamespace + @"\s*\.",
        RegexOptions.CultureInvariant);

    [Theory]
    [InlineData("using OrganizedCrime.Runtime;")]
    [InlineData("using UnityEngine;")]
    [InlineData("using Il2CppScheduleOne.Police;")]
    [InlineData("    var x = OrganizedCrime.Runtime.Foo.Bar;")]
    [InlineData("    UnityEngine.Object.Destroy(go);")]
    public void Forbidden_pattern_catches_engine_and_runtime_references(string line) =>
        Assert.Matches(Forbidden, line);

    // String literals are data, not references: Model compares native type NAMES
    // (FishWarehouseInteriorShellDefinition, SyndicateHqIdentity). Those name-string
    // dependencies are covered by Task 11's native inventory, not by this boundary.
    // Match strings before comments so comment markers inside a string cannot
    // hide a real reference later on the line. Keep whitespace between tokens.
    private static readonly Regex NonCode = new(
        @"@""(?:[^""]|"""")*""|""(?:[^""\\]|\\.)*""|//.*|/\*.*?\*/",
        RegexOptions.CultureInvariant);

    internal static bool Violates(string line) => Forbidden.IsMatch(NonCode.Replace(line, " "));

    public static IEnumerable<object[]> Oc201_forbidden_reference_samples()
    {
        var namespaces = new[]
        {
            "OrganizedCrime.Runtime", "UnityEngine", "S1API", "MelonLoader",
            "Harmony", "HarmonyLib", "FishNet", "Il2Cpp", "Il2CppSystem",
            "Il2CppScheduleOne", "Il2CppInterop", "Il2CppFishNet",
            "Il2CppFishNet.Object", "Il2CppFishNet.Managing",
            "Il2CppFishNet.Managing.Object", "Il2CppFishNet.Managing.Server",
            "Il2CppFishNet.Connection"
        };
        var forms = new[]
        {
            "using {0};", "using {0}.Nested;", "using global::{0};",
            "using static {0}.Type;", "using static global::{0}.Type;",
            "using Alias = {0};", "using Alias = {0}.Type;",
            "using Alias = global::{0};", "using Alias = global::{0}.Type;",
            "global using {0};", "global using global::{0};",
            "global using static {0}.Type;", "global using static global::{0}.Type;",
            "global using Alias = {0};", "global using Alias = global::{0};",
            "var value = {0}.Type.Member;", "var value = global::{0}.Type.Member;"
        };
        foreach (var ns in namespaces)
        foreach (var form in forms)
            yield return new object[] { string.Format(form, ns) };
    }

    [Theory]
    [MemberData(nameof(Oc201_forbidden_reference_samples))]
    public void Oc201_rejects_every_forbidden_namespace_in_every_form(string line)
    {
        Assert.Matches(Forbidden, line);
        Assert.True(Violates(line));
    }

    [Theory]
    [InlineData("var name = \"FishNet.Object.NetworkObject\";")]
    [InlineData("var name = @\"Harmony.Patch\";")]
    [InlineData("var name = \"\\\"FishNet.Object\\\"\";")]
    [InlineData("// FishNet.Object and Harmony.Patch are forbidden references.")]
    [InlineData("/// <see cref=\"UnityEngine.Object\"/> is documentation.")]
    [InlineData("var count = 1; // UnityEngine.Object and FishNet.Object")]
    [InlineData("/* HarmonyLib.Harmony and FishNet.Object */ var count = 1;")]
    [InlineData("using HarmonyCount;")]
    [InlineData("using FishNetwork;")]
    [InlineData("using FishNetwork.Object;")]
    [InlineData("using HarmonyLibHelpers;")]
    [InlineData("var count = HarmonyCount.Value + FishNetwork.Count;")]
    [InlineData("using System.Text;")]
    [InlineData("global using Alias = global::System.Text.StringBuilder;")]
    [InlineData("using OrganizedCrime.Model;")]
    [InlineData("global using Alias = global::OrganizedCrime.Model;")]
    [InlineData("using OrganizedCrime.RuntimeHelpers;")]
    [InlineData("var count = OrganizedCrime.RuntimeHelpers.Count;")]
    public void Oc201_allows_non_code_and_unrelated_identifiers(string line) =>
        Assert.False(Violates(line));

    [Theory]
    [InlineData("var name = \"//\"; FishNet.Object.NetworkObject value;")]
    [InlineData("/* a comment */ Harmony.Patch();")]
    [InlineData("FishNet.Object.NetworkObject value; // a comment")]
    [InlineData("var name = @\"/*\"; global::HarmonyLib.Harmony value;")]
    [InlineData("    global using Alias = global::FishNet.Object.NetworkObject;")]
    public void Oc201_catches_code_beside_non_code(string line) =>
        Assert.True(Violates(line));

    [Theory]
    [InlineData("using OrganizedCrime.Model;")]
    [InlineData("using System.Text.Json;")]
    [InlineData("namespace OrganizedCrime.Model;")]
    [InlineData("        hasMesh && string.Equals(componentTypeName, \"UnityEngine.Renderer\", StringComparison.Ordinal);")]
    [InlineData("        if (!string.Equals(door.DoorType, \"Il2CppScheduleOne.Doors.StaticDoor\", StringComparison.Ordinal))")]
    public void Boundary_allows_pure_references_and_type_names_in_strings(string line) =>
        Assert.False(Violates(line));

    [Fact]
    public void Boundary_still_catches_a_real_reference_next_to_a_string() =>
        Assert.True(Violates("    var name = \"x\"; UnityEngine.Object.Destroy(go);"));

    [Fact]
    public void Pure_folders_do_not_reference_runtime_or_engine_code()
    {
        var root = FindProductionRoot();
        var violations = new List<string>();
        foreach (var folder in PureFolders)
        {
            var path = Path.Combine(root, folder);
            if (!Directory.Exists(path))
                continue;
            foreach (var file in Directory.EnumerateFiles(path, "*.cs", SearchOption.AllDirectories))
            {
                var lines = File.ReadAllLines(file);
                for (var i = 0; i < lines.Length; i++)
                {
                    var trimmed = lines[i].TrimStart();
                    if (trimmed.StartsWith("//", StringComparison.Ordinal))
                        continue;
                    if (Violates(lines[i]))
                        violations.Add($"{Path.GetRelativePath(root, file)}:{i + 1}: {trimmed}");
                }
            }
        }
        Assert.True(violations.Count == 0,
            "Model, Persistence and Core must not reference Runtime or engine code:\n" + string.Join("\n", violations));
    }

    private static string FindProductionRoot()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "tools", "OrganizedCrime");
            if (File.Exists(Path.Combine(candidate, "OrganizedCrime.csproj")))
                return candidate;
        }
        throw new InvalidOperationException("Couldn't find tools/OrganizedCrime from the test output.");
    }
}
