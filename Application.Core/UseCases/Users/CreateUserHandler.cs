using Application.Core.DTOs.User;
using Application.Core.Entities;
using Application.Core.Interfaces.Handlers;
using Application.Core.Interfaces.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Core.UseCases.Users
{
    public class CreateUserHandler : ICreateUserHandler
    {
        private readonly IRepository<User> _repository;

        public CreateUserHandler(IRepository<User> repository)
        {
            _repository = repository;
        }

        public async Task<CreateUserResponse> Handle(CreateUserRequest request, CancellationToken ct)
        {
            if (string.IsNullOrWhiteSpace(request.Email))
                throw new ArgumentException("Email requerido");

            var user = new User(request.Name, request.Email);
            await _repository.AddAsync(user);
            await _repository.SaveChangesAsync();

            return new CreateUserResponse { Id = user.Id };
        }
    }
}
