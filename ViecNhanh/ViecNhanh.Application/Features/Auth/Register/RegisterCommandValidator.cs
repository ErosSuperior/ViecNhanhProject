using FluentValidation;

namespace ViecNhanh.Application.Features.Auth.Register;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleFor(x => x.Request.Email)
            .NotEmpty().WithMessage("Email is required")
            .EmailAddress().WithMessage("Invalid email format")
            .MaximumLength(255);

        RuleFor(x => x.Request.Password)
            .NotEmpty().WithMessage("Password is required")
            .MinimumLength(8).WithMessage("Password must be at least 8 characters")
            .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter")
            .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter")
            .Matches("[0-9]").WithMessage("Password must contain at least one number");

        RuleFor(x => x.Request.Role)
            .IsInEnum().WithMessage("Invalid role");

        RuleFor(x => x.Request.DisplayName)
            .MaximumLength(120).When(x => !string.IsNullOrEmpty(x.Request.DisplayName));

        RuleFor(x => x.Request.Phone)
            .Matches(@"^\+?[0-9]{10,15}$").WithMessage("Invalid phone number format")
            .When(x => !string.IsNullOrEmpty(x.Request.Phone));
    }
}

