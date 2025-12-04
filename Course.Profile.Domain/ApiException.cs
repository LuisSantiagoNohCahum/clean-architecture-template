using System.Net;

namespace Course.Profile.Domain;

public class ApiException: Exception
{
    /// <summary>
    /// The error code.
    /// </summary>
    public HttpStatusCode StatusCode { get; set; }

    /// <summary>
    /// The friendly message that the user can see.
    /// </summary>
    public string FriendlyMessage { get; set; }

    /// <summary>
    /// Initilizes a new instance of <see cref="ApiException"/>.
    /// </summary>
    /// <param name="friendlyMessage">The user-friendly message.</param>
    /// <param name="httpStatusCode">The error code.</param>
    public ApiException(string friendlyMessage, HttpStatusCode httpStatusCode = HttpStatusCode.InternalServerError): base(friendlyMessage)
    {
        StatusCode = httpStatusCode;
        FriendlyMessage = friendlyMessage;
    }

    /// <summary>
    /// Initilizes a new instance of <see cref="ApiException"/>.
    /// </summary>
    /// <param name="displayMessage">The user-friendly message.</param>
    /// <param name="innerException">The exception that throw the error.</param>
    /// <param name="httpStatusCode">The error code.</param>
    public ApiException(string displayMessage, Exception innerException, HttpStatusCode httpStatusCode = HttpStatusCode.InternalServerError) : base(displayMessage, innerException)
    {
        StatusCode = httpStatusCode;
        FriendlyMessage = displayMessage;
    }
}