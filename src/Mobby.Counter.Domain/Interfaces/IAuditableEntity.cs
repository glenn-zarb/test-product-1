namespace Mobby.Counter.Domain.Interfaces;

public interface IAuditableEntity
{
    DateTimeOffset CreatedAtUtc { get; }

    DateTimeOffset? LastModifiedAtUtc { get; }

    void SetCreatedAt(DateTimeOffset createdAtUtc);

    void SetLastModifiedAt(DateTimeOffset lastModifiedAtUtc);
}
