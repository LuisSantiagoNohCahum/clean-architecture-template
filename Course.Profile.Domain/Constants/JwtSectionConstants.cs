namespace Course.Profile.Domain.Constants;

/// <summary>
/// JWT configuration section constanst.
/// </summary>
public static class JwtSectionConstants
{
    /// <summary>
    /// Key from configuration SigninKey section.
    /// </summary>
    public const string JwtSigninKey = "Jwt:SigninKey";

    /// <summary>
    /// Key from configuration Issuer section. 
    /// </summary>
    public const string JwtIssuer = "Jwt:Issuer";

    /// <summary>
    /// Key from configuration Audience section.
    /// </summary>
    public const string JwtAudience = "Jwt:Audience";

    /// <summary>
    /// Key from configuration ExpireMinutes section.
    /// </summary>
    public const string JwtExpireMinutes = "Jwt:ExpireMinutes";
}