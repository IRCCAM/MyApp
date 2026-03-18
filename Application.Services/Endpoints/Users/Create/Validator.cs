using FastEndpoints;
using FluentValidation;

namespace Application.Services.Endpoints.Users.Create
{
    public class Validator : Validator<Request>
    {
        public Validator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("El nombre es requerido")
                .MinimumLength(3).WithMessage("Mínimo 3 caracteres");

            RuleFor(x => x.Email)
                .NotEmpty().WithMessage("El email es requerido")
                .EmailAddress().WithMessage("El email no es valido!");
        }
    }
}
