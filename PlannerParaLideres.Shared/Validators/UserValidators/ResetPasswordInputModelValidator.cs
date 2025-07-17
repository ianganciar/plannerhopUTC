using FluentValidation;
using PlannerParaLideres.Shared.DTOs.UserDtos;

namespace PlannerParaLideres.Shared.Validators.UserValidators;

public class ResetPasswordInputModelValidator : AbstractValidator<ResetPasswordInputModel>
{
    public ResetPasswordInputModelValidator()
    {
        RuleFor(x => x.NewPassword)
            .NotEmpty().WithMessage("A nova senha não pode estar vazia.")
            .MinimumLength(8).WithMessage("A senha deve ter pelo menos 8 caracteres.")
            .Matches("[A-Z]").WithMessage("A senha deve conter pelo menos uma letra maiúscula.")
            .Matches("[a-z]").WithMessage("A senha deve conter pelo menos uma letra minúscula.")
            .Matches("[0-9]").WithMessage("A senha deve conter pelo menos um número.")
            .Matches("[^a-zA-Z0-9]").WithMessage("A senha deve conter pelo menos um caractere especial.");

        RuleFor(x => x.ConfirmPassword)
            .NotEmpty().WithMessage("A confirmação da senha é obrigatória.")
            .Equal(x => x.NewPassword).WithMessage("As senhas não coincidem.");
    }

    public Func<object, string, Task<IEnumerable<string>>> ValidateValue => async (model, propertyName) =>
    {
        var result = await ValidateAsync(
            ValidationContext<ResetPasswordInputModel>.CreateWithOptions(
                (ResetPasswordInputModel)model,
                x => x.IncludeProperties(propertyName)
            )
        );

        return result.IsValid
            ? Array.Empty<string>()
            : result.Errors.Select(e => e.ErrorMessage);
    };
}
