using FastEndpoints;
using Application.Core.Interfaces.Handlers;

namespace Application.Services.Endpoints.Users.Create
{
    public class Endpoint : Endpoint<Request, Response, Mapper>
    {
        private readonly ICreateUserHandler _handler;

        public Endpoint(ICreateUserHandler handler)
        {
            _handler = handler;
        }

        public override void Configure()
        {
            Post("/users");
            AllowAnonymous();
        }

        public override async Task HandleAsync(Request req, CancellationToken ct)
        {
            var coreRequest = Map.ToEntity(req);
            var result = await _handler.Handle(coreRequest, ct);
            await SendAsync(new Response { Id = result.Id }, cancellation: ct);
        }
    }
}