using System.ComponentModel.DataAnnotations;

namespace Course.Profile.Domain.Abstractions;

public class Entity<TKey>: AuditFields where TKey: notnull
{
    [Key]
    public TKey Id { get; set; }
}