using Xunit;

namespace TutorMatching.Tests;

public static class IntegrationDependencies
{
    public static string Require(string name) => Environment.GetEnvironmentVariable(name) is { Length: > 0 } value
        ? value : throw new InvalidOperationException($"Required integration dependency {name} is missing. Run scripts/test-integration.ps1.");
    public static string? SkipReason(string name) =>
        string.IsNullOrWhiteSpace(Environment.GetEnvironmentVariable(name)) && Environment.GetEnvironmentVariable("REQUIRE_INTEGRATION_TESTS") != "1"
            ? $"Requires {name}; run scripts/test-integration.ps1 with isolated dependencies." : null;
}
public sealed class IntegrationFactAttribute : FactAttribute
{
    public IntegrationFactAttribute(string dependency) { Skip = IntegrationDependencies.SkipReason(dependency); }
}
public sealed class IntegrationTheoryAttribute : TheoryAttribute
{
    public IntegrationTheoryAttribute(string dependency) { Skip = IntegrationDependencies.SkipReason(dependency); }
}
