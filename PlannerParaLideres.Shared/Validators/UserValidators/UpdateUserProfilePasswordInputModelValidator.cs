using FluentValidation;
using PlannerParaLideres.Shared.DTOs.UserDtos;

namespace PlannerParaLideres.Shared.Validators.UserValidators;
public class UpdateUserProfilePasswordInputModelValidator : AbstractValidator<UpdateUserProfilePasswordInputModel>
{
    public UpdateUserProfilePasswordInputModelValidator()
    {

        RuleFor(x => x.CurrentPassword)
            .NotEmpty()
            .WithMessage("A senha atual não pode estar vazia.");

        RuleFor(x => x.NewPassword)
            .NotEmpty()
                .WithMessage("A nova senha não pode estar vazia.")
                .MinimumLength(8).WithMessage("A senha deve ter pelo menos 8 caracteres.")
                .Matches("[A-Z]").WithMessage("A senha deve conter pelo menos uma letra maiúscula.")
                .Matches("[a-z]").WithMessage("A senha deve conter pelo menos uma letra minúscula.")
                .Matches("[0-9]").WithMessage("A senha deve conter pelo menos um número.")
                .Matches("[^a-zA-Z0-9]").WithMessage("A senha deve conter pelo menos um caractere especial.");        
    }

    public Func<object, string, Task<IEnumerable<string>>> ValidateValue => async (model, propertyName) =>
    {
        var result = await ValidateAsync(ValidationContext<UpdateUserProfilePasswordInputModel>.CreateWithOptions((UpdateUserProfilePasswordInputModel)model, x => x.IncludeProperties(propertyName)));
        if (result.IsValid)
            return Array.Empty<string>();
        return result.Errors.Select(e => e.ErrorMessage);
    };

}