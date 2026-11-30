using System.Text.RegularExpressions;

namespace TutorMatching.Architecture.Tests;

public sealed class FeatureBoundaryTests
{
    private static string Root
    {
        get
        {
            var folder = new DirectoryInfo(AppContext.BaseDirectory);
            while (folder is not null && !File.Exists(Path.Combine(folder.FullName, "TutorMatching.slnx"))) folder = folder.Parent;
            return folder?.FullName ?? throw new InvalidOperationException("Repository not found.");
        }
    }

    private static IEnumerable<string> Sources(string area) => Directory.GetFiles(Path.Combine(Root, "src", area), "*.cs", SearchOption.AllDirectories)
        .Where(file => !file.Replace('\\', '/').Contains("/obj/", StringComparison.Ordinal) && !file.Replace('\\', '/').Contains("/bin/", StringComparison.Ordinal));

    [Fact]
    public void DomainDoesNotImportApplicationOrTechnicalAdapters()
    {
        var files = Sources("Services").Concat(Sources("Gateway")).Where(file => file.Replace('\\', '/').Contains("/Domain/", StringComparison.Ordinal)).ToArray();
        Assert.NotEmpty(files);
        foreach (var file in files)
        {
            var source = File.ReadAllText(file);
            Assert.False(Regex.IsMatch(source, @"(?m)^using .*?(Microsoft\.EntityFrameworkCore|Microsoft\.AspNetCore|StackExchange\.Redis|Npgsql|System\.Net\.Http|\.Application|\.Infrastructure)"), file);
        }
    }

    [Fact]
    public void ServiceUseCasesDoNotReturnHttpResultsOrReceiveHttpContext()
    {
        foreach (var file in Sources("Services").Where(file => file.Replace('\\', '/').Contains("/Application/", StringComparison.Ordinal)))
            Assert.False(Regex.IsMatch(File.ReadAllText(file), @"\b(HttpContext|IResult)\b|\bResults\.|RequestServices"), file);
    }

    [Fact]
    public void ServiceEndpointsOnlyBindAndDispatch()
    {
        foreach (var file in Sources("Services").Where(file => file.EndsWith("Endpoints.cs", StringComparison.Ordinal)))
        {
            var source = File.ReadAllText(file);
            Assert.Contains("/Api/", file.Replace('\\', '/'), StringComparison.Ordinal);
            Assert.False(Regex.IsMatch(source, @"SaveChanges|AsNoTracking|BeginTransaction|FromSql|\bnew HttpRequestMessage|\bforeach\s*\(|\bif\s*\("), file);
        }
    }

    [Fact]
    public void LegacyTechnicalBucketsHaveNoSourceFiles()
    {
        foreach (var project in Directory.GetFiles(Path.Combine(Root, "src", "Services"), "*.csproj", SearchOption.AllDirectories))
            foreach (var name in new[] { "Endpoints", "Domain", "Security" })
            {
                var path = Path.Combine(Path.GetDirectoryName(project)!, name);
                Assert.True(!Directory.Exists(path) || !Directory.EnumerateFiles(path, "*.cs", SearchOption.AllDirectories).Any(), path);
            }
    }
}
