namespace Course.Profile.Domain.Constants;

/// <summary>
/// Session custom claims of the currently logged-in user.
/// </summary>
public static class CustomClaimsConstants
{
    /// <summary>
    /// The current Id oh the logged-in user.
    /// </summary>
    public const string UserId = "user_id";

    /// <summary>
    /// The current email of the logged-in user.
    /// </summary>
    public const string Email = "email";

    /// <summary>
    /// The current role of the logged-in user.
    /// </summary>
    public const string Role = "role";
}