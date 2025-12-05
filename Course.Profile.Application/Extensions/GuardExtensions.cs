namespace Course.Profile.Application.Extensions;

public static class GuardExtensions
{
    /// <summary>
    /// Ensure that the current string value is valid.
    /// </summary>
    /// <param name="source">The current value.</param>
    /// <param name="fieldName">The param name.</param>
    public static void Guard(this string source, string fieldName)
    {
        ArgumentNullException.ThrowIfNull(source, fieldName);
        ArgumentException.ThrowIfNullOrEmpty(source, fieldName);
    }

    /// <summary>
    /// Ensure that the current object value is valid.
    /// </summary>
    /// <param name="source">The current value.</param>
    /// <param name="fieldName">The param name.</param>
    /// <param name="message">The error message that causes the exception</param>
    public static void Guard(this object source, string fieldName)
    {
        ArgumentNullException.ThrowIfNull(source, fieldName);
    }

    /// <summary>
    /// Ensure that the current object value is valid.
    /// </summary>
    /// <param name="source">The current value.</param>
    /// <param name="fieldName">The param name.</param>
    /// <param name="message">The error message that causes the exception</param>
    public static void Guard(this object source, string fieldName, string message)
    {
        _ = source ?? throw new ArgumentNullException(fieldName, message);
    }

    /// <summary>
    /// Ensure that the current string value is valid.
    /// </summary>
    /// <param name="source">The current value.</param>
    /// <param name="fieldName">The param name.</param>
    /// <param name="message">The error message that causes the exception</param>
    public static void Guard(this string source, string fieldName, string message)
    {
        _ = source ?? throw new ArgumentNullException(fieldName, message);

        if (string.IsNullOrEmpty(source))
        {
            throw new ArgumentException(message, fieldName);
        }
    }
}

