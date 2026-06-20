using FluentValidation;
using LogiTrack.Core.Constants;
using LogiTrack.Core.Requests;

namespace LogiTrack.Core.Validators;

public class RegisterRequestValidator : AbstractValidator<RegisterRequest>
{
    public RegisterRequestValidator()
    {
        RuleFor(x => x.Email).NotEmpty().EmailAddress();
        RuleFor(x => x.Password).NotEmpty().MinimumLength(6);
        RuleFor(x => x.Role)
            .Must(r => r is null || Roles.IsValid(r))
            .WithMessage($"Role must be '{Roles.Manager}' or '{Roles.Staff}'.");
    }
}
