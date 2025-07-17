using FluentValidation;
using PlannerParaLideres.Shared.DTOs.UserDtos;

namespace PlannerParaLideres.Shared.Validators.UserValidators;

public class RegisterUserInputModelValidator : AbstractValidator<RegisterUserInputModel>
{
    public RegisterUserInputModelValidator()
    {
        RuleFor(x => x.FirstName)
     .NotEmpty().WithMessage("O nome é obrigatório.")
     .MinimumLength(2).WithMessage("O nome deve ter pelo menos 2 caracteres.")
     .MaximumLength(50).WithMessage("O nome deve ter no máximo 50 caracteres.")
     .Matches(@"^[a-zA-ZÀ-ÿ\s]+$").WithMessage("O nome deve conter apenas letras e espaços.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("O sobrenome é obrigatório.")
            .MinimumLength(2).WithMessage("O sobrenome deve ter pelo menos 2 caracteres.")
            .MaximumLength(50).WithMessage("O sobrenome deve ter no máximo 50 caracteres.")
            .Matches(@"^[a-zA-ZÀ-ÿ\s]+$").WithMessage("O sobrenome deve conter apenas letras e espaços.");

        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("O e-mail é obrigatório.")
            .EmailAddress().WithMessage("Formato de e-mail inválido.")
            .MaximumLength(100).WithMessage("O e-mail deve ter no máximo 100 caracteres.");

        //RuleFor(x => x.Password)
        //    .NotEmpty().WithMessage("Password is required.")
        //    .MinimumLength(8).WithMessage("Password must be at least 8 characters long.")
        //    .Matches("[A-Z]").WithMessage("Password must contain at least one uppercase letter.")
        //    .Matches("[a-z]").WithMessage("Password must contain at least one lowercase letter.")
        //    .Matches("[0-9]").WithMessage("Password must contain at least one number.")
        //    .Matches("[^a-zA-Z0-9]").WithMessage("Password must contain at least one special character.");

        //RuleFor(x => x.ConfirmPassword)
        //    .Equal(x => x.Password).WithMessage("Password confirmation does not match the password.")
        //    .NotEmpty().WithMessage("Password confirmation is required.");
    }

    public Func<object, string, Task<IEnumerable<string>>> ValidateValue => async (model, propertyName) =>
    {
        var result = await ValidateAsync(ValidationContext<RegisterUserInputModel>.CreateWithOptions((RegisterUserInputModel)model, x => x.IncludeProperties(propertyName)));
        if (result.IsValid)
            return Array.Empty<string>();
        return result.Errors.Select(e => e.ErrorMessage);
    };
}
