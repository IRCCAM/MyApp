namespace Application.Core.DTOs.User
{
    public class CreateUserRequest
    {
        public string Name { get; set; } = default!;
        public string Email { get; set; } = default!;
    }
}
