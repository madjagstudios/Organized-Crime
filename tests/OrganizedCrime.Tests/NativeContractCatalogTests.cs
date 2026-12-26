using OrganizedCrime.Runtime.Native;
using Xunit;

namespace OrganizedCrime.Tests;

public sealed class NativeContractCatalogTests
{
    public static IEnumerable<object[]> Consumers() => NativeContractCatalog.Create()
        .Select(set => new object[] { set.Consumer });

    [Theory]
    [MemberData(nameof(Consumers))]
    public void Oc156_full_catalog_has_nonempty_matching_shapes_for_each_consumer(string consumer)
    {
        var set = Assert.Single(NativeContractCatalog.Create(), s => s.Consumer == consumer);
        Assert.False(string.IsNullOrWhiteSpace(set.SourcePath));
        var contracts = set.Read().ToArray();
        Assert.NotEmpty(contracts);
        Assert.All(contracts, c => Assert.Equal(set.Consumer, c.Consumer));
        var report = NativeContractCheck.VerifySets(new[] { set });
        Assert.True(report.Warnings.Count == 0, string.Join(Environment.NewLine, report.Warnings));
        Assert.Equal(contracts.Length, report.OkCount);
    }

    [Fact]
    public void Oc156_every_mapped_source_is_in_catalog_with_no_extra_or_duplicate_consumer()
    {
        var root = new DirectoryInfo(AppContext.BaseDirectory);
        while (root is not null && !File.Exists(Path.Combine(root.FullName, "tests/OrganizedCrime.Tests/Fixtures/native-inventory.md")))
            root = root.Parent;
        Assert.NotNull(root);
        var mapped = File.ReadLines(Path.Combine(root!.FullName, "tests/OrganizedCrime.Tests/Fixtures/native-inventory.md"))
            .Where(line => line.StartsWith("| tools/OrganizedCrime/", StringComparison.Ordinal))
            .Select(line => line.Split('|').Select(s => s.Trim().Trim('`')).ToArray())
            .Where(cells => cells[4] == "declared").Select(cells => cells[1]).ToHashSet(StringComparer.Ordinal);
        var catalog = NativeContractCatalog.Create().ToArray();
        Assert.NotEmpty(mapped);
        Assert.Equal(mapped.OrderBy(s => s), catalog.Select(s => s.SourcePath!).Distinct().OrderBy(s => s));
        Assert.Equal(catalog.Length, catalog.Select(s => s.Consumer).Distinct().Count());
    }

    [Fact]
    public void Oc156_one_failed_consumer_factory_does_not_hide_other_catalog_entries()
    {
        var sets = NativeContractCatalog.Create().ToArray();
        var expected = NativeContractCheck.VerifySets(sets);
        Assert.Empty(expected.Warnings);
        var lost = sets[0].Read().Count();
        sets[0] = sets[0] with { Read = () => throw new TypeLoadException("planted declaration failure") };
        var report = NativeContractCheck.VerifySets(sets);
        Assert.Contains(sets[0].Consumer, Assert.Single(report.Warnings));
        Assert.Equal(expected.OkCount - lost, report.OkCount);
    }
}
