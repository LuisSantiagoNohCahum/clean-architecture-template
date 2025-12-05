namespace Course.Profile.Domain.Abstractions;

/// <summary>
/// Defines audit control fields.
/// </summary>
public class AuditFields
{
    /// <summary>
    /// Entity created date.
    /// </summary>
    public DateTime? CreatedAt { get; set; }

    /// <summary>
    /// Entity created by.
    /// </summary>
    public string CreatedBy { get; set; }

    /// <summary>
    /// Entity updated date.
    /// </summary>
    public DateTime? UpdatedAt { get; set; }

    /// <summary>
    /// Entity updated by.
    /// </summary>
    public string UpdatedBy { get; set; }
}