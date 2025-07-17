using FluentValidation;
using PlannerParaLideres.Shared.DTOs.UserDtos;

namespace PlannerParaLideres.Shared.Validators.UserValidators;
public class LoginUserInputModelValidator : AbstractValidator<LoginUserInputModel>
{
    public LoginUserInputModelValidator()
    {
        RuleFor(x => x.Email)
            .NotEmpty().WithMessage("O e-mail é obrigatório.")
            .EmailAddress().WithMessage("Formato de e-mail inválido.");

        RuleFor(x => x.Password)
            .NotEmpty().WithMessage("A senha é obrigatória.");
    }

    public Func<object, string, Task<IEnumerable<string>>> ValidateValue => async (model, propertyName) =>
    {
        var result = await ValidateAsync(ValidationContext<LoginUserInputModel>.CreateWithOptions((LoginUserInputModel)model, x => x.IncludeProperties(propertyName)));
        if (result.IsValid)
            return Array.Empty<string>();
        return result.Errors.Select(e => e.ErrorMessage);
    };
}
