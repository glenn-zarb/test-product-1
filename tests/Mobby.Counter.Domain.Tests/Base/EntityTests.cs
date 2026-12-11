using Mobby.Counter.Domain.Base;

namespace Mobby.Counter.Domain.Tests.Base;

public class EntityTests
{
    [Fact]
    public void Equals_ReturnsTrue_WhenSameTypeAndId()
    {
        var left = new SampleEntity(42);
        var right = new SampleEntity(42);

        Assert.Equal(left, right);
        Assert.True(left == right);
    }

    [Fact]
    public void Equals_ReturnsFalse_WhenDifferentTypeWithSameId()
    {
        var left = new SampleEntity(42);
        var right = new OtherSampleEntity(42);

        Assert.False(left.Equals(right));
        Assert.True(left != right);
    }

    private sealed class SampleEntity(int id) : Entity<int>(id);

    private sealed class OtherSampleEntity(int id) : Entity<int>(id);
}
