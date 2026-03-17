namespace Application.Services.Endpoints.Users.Create
{
    public class Request
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
    }
}
