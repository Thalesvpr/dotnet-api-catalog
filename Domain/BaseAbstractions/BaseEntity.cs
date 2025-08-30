namespace Domain.BaseAbstractions;

public abstract class BaseEntity : IEquatable<BaseEntity>
{
    public Guid Id { get; }
    public DateTime CreatedAt { get; }
    public DateTime UpdatedAt { get; private set; }
    public DateTime? DeletedAt { get; private set; }
    public bool IsDeleted => DeletedAt.HasValue;

    protected BaseEntity()
    {
        Id = Guid.NewGuid();
        var now = DateTime.UtcNow;
        CreatedAt = now;
        UpdatedAt = now;
    }

    protected BaseEntity(Guid id)
    {
        Id = id;
        var now = DateTime.UtcNow;
        CreatedAt = now;
        UpdatedAt = now;
    }

    public void Touch()
    {
        UpdatedAt = DateTime.UtcNow;
    }

    public void MarkAsDeleted()
    {
        if (!IsDeleted)
        {
            DeletedAt = DateTime.UtcNow;
            Touch();
        }
    }

    public void Restore()
    {
        DeletedAt = null;
    }

    // ------------------ Equality: Id + Tipo ------------------

    public bool Equals(BaseEntity? other)
    {
        if (ReferenceEquals(this, other)) return true;
        if (other is null) return false;

        // entidades de tipos diferentes não são iguais
        if (GetType() != other.GetType()) return false;

        return Id == other.Id;
    }

    public override bool Equals(object? obj)
        => obj is BaseEntity other && Equals(other);

    public override int GetHashCode()
        => HashCode.Combine(GetType(), Id);

    public static bool operator ==(BaseEntity? left, BaseEntity? right)
        => left is null ? right is null : left.Equals(right);

    public static bool operator !=(BaseEntity? left, BaseEntity? right)
        => !(left == right);
}