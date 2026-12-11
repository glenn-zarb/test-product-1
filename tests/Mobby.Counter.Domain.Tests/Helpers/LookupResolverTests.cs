using Mobby.Counter.Domain.Helpers;
using Mobby.Counter.Domain.Lookups;

namespace Mobby.Counter.Domain.Tests.Helpers;

public class LookupResolverTests
{
    [Fact]
    public void ResolveById_ReturnsMatchingLookup()
    {
        var lookups = new[]
        {
            new SampleLookup(1, "one"),
            new SampleLookup(2, "two")
        };

        var result = LookupResolver.ResolveById<SampleLookup, int>(lookups, 2);

        Assert.Equal(2, result.Id);
        Assert.Equal("two", result.Name);
    }

    [Fact]
    public void ResolveById_ThrowsWhenLookupIsMissing()
    {
        var lookups = new[] { new SampleLookup(1, "one") };

        Assert.Throws<KeyNotFoundException>(() => LookupResolver.ResolveById<SampleLookup, int>(lookups, 3));
    }

    [Fact]
    public void TryResolveById_ReturnsFalseAndNullWhenMissing()
    {
        var lookups = new[] { new SampleLookup(1, "one") };

        var found = LookupResolver.TryResolveById<SampleLookup, int>(lookups, 3, out var lookup);

        Assert.False(found);
        Assert.Null(lookup);
    }

    private sealed class SampleLookup(int id, string name) : Lookup<int>(id, name);
}
