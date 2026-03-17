using FastEndpoints;
using System.Globalization;
using Application.Core.Entities;
using Application.Core.DTOs.User;

namespace Application.Services.Endpoints.Users.Create
{
    public class Mapper : Mapper<Request, Response, CreateUserRequest>
    {
        static readonly CultureInfo _culture = new("en-US");

        public override CreateUserRequest ToEntity(Request r)
            => new()
            {
                Name = _culture.TextInfo.ToTitleCase(r.Name),
                Email = r.Email.ToLower(),
            };

        public override Response FromEntity(CreateUserRequest e) 
        => new();

        //=> new ()
        //    {
        //        Id = e.Id
    };
}
