using Application.Core.DTOs.User;

namespace Application.Core.Interfaces.Handlers
{
    public interface ICreateUserHandler
    {
        Task<CreateUserResponse> Handle(CreateUserRequest request, CancellationToken c);
    }
}
