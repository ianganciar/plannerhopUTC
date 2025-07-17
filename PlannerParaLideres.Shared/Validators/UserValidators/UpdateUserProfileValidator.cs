using FluentValidation;
using PlannerParaLideres.Shared.DTOs.UserDtos;

namespace PlannerParaLideres.Shared.Validators.UserValidators;

public class UpdateUserProfileValidator : AbstractValidator<UpdateUserProfileInputModel>
{
    public UpdateUserProfileValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("O nome é obrigatório.")
            .MinimumLength(2).WithMessage("O nome deve ter pelo menos 2 caracteres.")
            .MaximumLength(50).WithMessage("O nome pode ter no máximo 50 caracteres.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("O sobrenome é obrigatório.")
            .MinimumLength(2).WithMessage("O sobrenome deve ter pelo menos 2 caracteres.")
            .MaximumLength(50).WithMessage("O sobrenome pode ter no máximo 50 caracteres.");

        RuleFor(x => x.NewPassword)
            .NotEmpty().When(x => !string.IsNullOrEmpty(x.CurrentPassword))
                .WithMessage("A nova senha não pode estar vazia.")
                .MinimumLength(8).WithMessage("A senha deve ter pelo menos 8 caracteres.")
                .Matches("[A-Z]").WithMessage("A senha deve conter pelo menos uma letra maiúscula.")
                .Matches("[a-z]").WithMessage("A senha deve conter pelo menos uma letra minúscula.")
                .Matches("[0-9]").WithMessage("A senha deve conter pelo menos um número.")
                .Matches("[^a-zA-Z0-9]").WithMessage("A senha deve conter pelo menos um caractere especial.");

        RuleFor(x => x.CurrentPassword)
            .NotEmpty().When(x => !string.IsNullOrEmpty(x.CurrentPassword))
            .WithMessage("A senha atual não pode estar vazia.");
    }

    public Func<object, string, Task<IEnumerable<string>>> ValidateValue => async (model, propertyName) =>
    {
        var result = await ValidateAsync(ValidationContext<UpdateUserProfileInputModel>.CreateWithOptions((UpdateUserProfileInputModel)model, x => x.IncludeProperties(propertyName)));
        if (result.IsValid)
            return Array.Empty<string>();
        return result.Errors.Select(e => e.ErrorMessage);
    };

}