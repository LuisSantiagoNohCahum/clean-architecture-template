
namespace Course.Profile.API.Endpoints
{
    internal sealed class PutEntity 
    {
        public string Email { get; set; }
        public string Name { get; set; }
    }
    internal sealed class PutDto
    {
        [FromRoute]
        public int UserId { get; set; }

        [FromBody]
        public PutEntity UpdateData { get; set; }
    };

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
