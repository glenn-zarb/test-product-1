using Mobby.Counter.Domain.Interfaces;

namespace Mobby.Counter.Domain.Base;

public abstract class AuditableEntity<TKey> : Entity<TKey>, IAuditableEntity
    where TKey : notnull
{
    protected AuditableEntity(TKey id)
        : base(id)
    {
    }

    public DateTimeOffset CreatedAtUtc { get; private set; }

    public DateTimeOffset? LastModifiedAtUtc { get; private set; }

    public void SetCreatedAt(DateTimeOffset createdAtUtc)
    {
        CreatedAtUtc = createdAtUtc.ToUniversalTime();
    }

    public void SetLastModifiedAt(DateTimeOffset lastModifiedAtUtc)
    {
        LastModifiedAtUtc = lastModifiedAtUtc.ToUniversalTime();
    }
}
