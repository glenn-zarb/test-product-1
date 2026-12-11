using Mobby.Counter.Domain.Lookups;

namespace Mobby.Counter.Domain.Helpers;

public static class LookupResolver
{
    public static bool TryResolveById<TLookup, TKey>(
        IEnumerable<TLookup> lookups,
        TKey id,
        out TLookup? lookup)
        where TLookup : Lookup<TKey>
        where TKey : notnull
    {
        lookup = lookups.FirstOrDefault(item => EqualityComparer<TKey>.Default.Equals(item.Id, id));
        return lookup is not null;
    }

    public static TLookup ResolveById<TLookup, TKey>(
        IEnumerable<TLookup> lookups,
        TKey id)
        where TLookup : Lookup<TKey>
        where TKey : notnull
    {
        return TryResolveById(lookups, id, out var lookup)
            ? lookup!
            : throw new KeyNotFoundException($"Lookup with id '{id}' was not found.");
    }
}
