using System.ComponentModel.DataAnnotations;

namespace Course.Profile.Domain.Abstractions;

/// <summary>
/// Defines a base entity model.
/// </summary>
/// <typeparam name="TKey">The key field type.</typeparam>
public class Entity<TKey>: AuditFields where TKey: notnull
{
    /// <summary>
    /// The Key field.
    /// </summary>
    [Key]
    public TKey Id { get; set; }
}

/// <summary>
/// Defines a base entity model with the key field as <see cref="int"/>.
/// </summary>
public class Entity: Entity<int>;