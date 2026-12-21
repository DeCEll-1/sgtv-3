using StarsectorSystemEntities.Logic.Data;
using StarsectorSystemEntities.Logic.Validation;
using Xunit;
using Xunit.Abstractions;

namespace StarsectorSystemEntities.Logic.Tests;

public sealed class GameCatalogIssueTests
{
    private readonly ITestOutputHelper _output;

    public GameCatalogIssueTests(ITestOutputHelper output) => _output = output;

    [Fact]
    public void Build_GameFiles_ProducesCatalogAndNoErrors()
    {
        var entries = LoadFolderEntries(
            Path.Combine(AppContext.BaseDirectory, "TestData"),
            sourceName: "vanilla",
            loadOrder: 0);

        Assert.NotEmpty(entries);

        try
        {
            var result = new CatalogLoader().Build(entries);

            WriteIssues(result.Issues);

            Assert.NotNull(result.Catalog);
            Assert.NotEmpty(result.Catalog.Industries);
            Assert.NotEmpty(result.Catalog.Submarkets);
            Assert.NotEmpty(result.Catalog.MarketConditions);
            Assert.NotEmpty(result.Catalog.PlanetGenData);
            Assert.NotEmpty(result.Catalog.PlanetConfigs);
            Assert.NotEmpty(result.Catalog.CustomEntities);

            var errors = result.Issues.Where(i => i.Severity == Severity.Error).ToList();
            Assert.Empty(errors);
        }
        finally
        {
            foreach (var entry in entries)
                entry.Content.Dispose();
        }
    }

    private static List<RawDataEntry> LoadFolderEntries(string rootDir, string sourceName, int loadOrder)
    {
        Assert.True(Directory.Exists(rootDir), $"Test data folder not found: {rootDir}");

        var source = new DataSourceInfo(sourceName, loadOrder);
        var entries = new List<RawDataEntry>();

        foreach (var file in Directory.EnumerateFiles(rootDir, "*", SearchOption.AllDirectories)
                     .OrderBy(p => p, StringComparer.OrdinalIgnoreCase))
        {
            var virtualPath = Path.GetRelativePath(rootDir, file).Replace('\\', '/');
            var stream = File.OpenRead(file);
            entries.Add(new RawDataEntry(source, virtualPath, stream));
        }

        return entries;
    }

    private void WriteIssues(IReadOnlyList<ValidationIssue> issues)
    {
        _output.WriteLine($"Total issues: {issues.Count}");
        foreach (var group in issues.GroupBy(i => i.Severity).OrderBy(g => g.Key))
            _output.WriteLine($"  {group.Key}: {group.Count()}");

        foreach (var issue in issues.Where(i => i.Severity != Severity.Info))
        {
            _output.WriteLine($"[{issue.Severity}] {issue.TargetId}: {issue.Message}");

            for (var ex = issue.Ex; ex is not null; ex = ex.InnerException)
            {
                _output.WriteLine($"    {ex.GetType().Name}: {ex.Message}");
                if (!string.IsNullOrWhiteSpace(ex.StackTrace))
                    _output.WriteLine(ex.StackTrace);
            }
        }
    }
}