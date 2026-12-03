using FluentValidation;

namespace SalonSaaS.Application.Features.Auth.Logout;

public sealed class LogoutCommandValidator
    : AbstractValidator<LogoutCommand>
{
    public LogoutCommandValidator()
    {
        RuleFor(x => x.RefreshToken)
            .NotEmpty()
            .WithMessage("Le Refresh Token est obligatoire.");
    }
}
