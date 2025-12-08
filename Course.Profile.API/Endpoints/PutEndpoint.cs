
namespace Course.Profile.API.Endpoints
{
    internal sealed record PutEntity(string Email, string Name);

    internal sealed record PutDto([FromRoute] int UserId, [FromBody] PutEntity UpdateData);

    internal class PutEndpoint : MinimalEndpoint<PutDto, string>
    {
        protected override void Configure()
        {
            WithRoute("Without/Put/{UserId}");
            WithMethod(MinimalHttpMethod.Put);
        }

        protected override async Task<string> HandleAsync(PutDto request, CancellationToken cancellationToken)
        {
            return await Task.FromResult($"User {request.UserId} Name: {request.UpdateData.Name}");
        }
    }
}
