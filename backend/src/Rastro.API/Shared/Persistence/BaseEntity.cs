namespace Rastro.API.Shared.Persistence;

/// <summary>
/// Base class for entities using SQL Server INT IDENTITY primary keys.
/// </summary>
public abstract class BaseEntity
{
    public int Id { get; set; }
}

/// <summary>
/// Base class for entities tracking UTC creation and update timestamps.
/// </summary>
public abstract class AuditableEntity : BaseEntity
{
    public DateTime CreatedAtUtc { get; set; }
    public DateTime? UpdatedAtUtc { get; set; }
}
