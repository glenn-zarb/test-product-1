using Mobby.Counter.Domain.Base;

namespace Mobby.Counter.Domain.Lookups;

public abstract class Lookup<TKey> : Entity<TKey>
    where TKey : notnull
{
    protected Lookup(TKey id, string name)
        : base(id)
    {
        Name = string.IsNullOrWhiteSpace(name)
            ? throw new ArgumentException("Lookup name cannot be empty.", nameof(name))
            : name;
    }

    public string Name { get; private set; }

    public void Rename(string name)
    {
        Name = string.IsNullOrWhiteSpace(name)
            ? throw new ArgumentException("Lookup name cannot be empty.", nameof(name))
            : name;
    }
}
