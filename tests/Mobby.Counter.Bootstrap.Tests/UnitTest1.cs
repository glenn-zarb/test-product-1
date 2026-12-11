namespace Mobby.Counter.Bootstrap.Tests;

public class SolutionBootstrapValidationTests : IDisposable
{
    private const string CanonicalSolutionFileName = "Mobby.Counter.sln";
    private readonly List<string> _tempDirectories = [];

    [Fact]
    public void RepositoryRoot_CanonicalSolutionFileName_ExpectedPresent()
    {
        var repositoryRoot = FindRepositoryRoot();

        var rootSolutions = Directory.GetFiles(repositoryRoot, "*.sln", SearchOption.TopDirectoryOnly)
            .Select(path => Path.GetFileName(path) ?? string.Empty)
            .ToArray();

        Assert.Equal([CanonicalSolutionFileName], rootSolutions);
    }

    [Fact]
    public void IsCanonicalSolutionLayout_DifferentRootSolutionName_ExpectedFalse()
    {
        var root = CreateTempRoot();
        File.WriteAllText(Path.Combine(root, "Wrong.Name.sln"), string.Empty);

        var isValid = IsCanonicalSolutionLayout(root);

        Assert.False(isValid);
    }

    [Fact]
    public void IsCanonicalSolutionLayout_AdditionalRootSolutionFile_ExpectedFalse()
    {
        var root = CreateTempRoot();
        File.WriteAllText(Path.Combine(root, CanonicalSolutionFileName), string.Empty);
        File.WriteAllText(Path.Combine(root, "Extra.sln"), string.Empty);

        var isValid = IsCanonicalSolutionLayout(root);

        Assert.False(isValid);
    }

    public void Dispose()
    {
        foreach (var path in _tempDirectories)
        {
            if (Directory.Exists(path))
            {
                Directory.Delete(path, recursive: true);
            }
        }
    }

    private static bool IsCanonicalSolutionLayout(string repositoryRoot)
    {
        var rootSolutions = Directory.GetFiles(repositoryRoot, "*.sln", SearchOption.TopDirectoryOnly)
            .Select(path => Path.GetFileName(path))
            .OfType<string>()
            .ToArray();

        return rootSolutions.Length == 1 &&
               string.Equals(rootSolutions[0], CanonicalSolutionFileName, StringComparison.Ordinal);
    }

    private string CreateTempRoot()
    {
        var root = Directory.CreateTempSubdirectory(nameof(SolutionBootstrapValidationTests)).FullName;
        _tempDirectories.Add(root);
        return root;
    }

    private static string FindRepositoryRoot()
    {
        var current = new DirectoryInfo(AppContext.BaseDirectory);

        while (current is not null)
        {
            var candidateSolution = Path.Combine(current.FullName, CanonicalSolutionFileName);
            if (File.Exists(candidateSolution))
            {
                return current.FullName;
            }

            current = current.Parent;
        }

        throw new DirectoryNotFoundException(
            $"Unable to locate repository root containing '{CanonicalSolutionFileName}' from '{AppContext.BaseDirectory}'.");
    }
}
