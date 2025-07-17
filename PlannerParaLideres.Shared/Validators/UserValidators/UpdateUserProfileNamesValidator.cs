using FluentValidation;
using PlannerParaLideres.Shared.DTOs.UserDtos;

namespace PlannerParaLideres.Shared.Validators.UserValidators;
public class UpdateUserProfileNamesValidator : AbstractValidator<UpdateUserProfileNames>
{
    public UpdateUserProfileNamesValidator()
    {
        RuleFor(x => x.FirstName)
            .NotEmpty().WithMessage("O nome é obrigatório.")
            .MinimumLength(2).WithMessage("O nome deve ter pelo menos 2 caracteres.")
            .MaximumLength(50).WithMessage("O nome pode ter no máximo 50 caracteres.");

        RuleFor(x => x.LastName)
            .NotEmpty().WithMessage("O sobrenome é obrigatório.")
            .MinimumLength(2).WithMessage("O sobrenome deve ter pelo menos 2 caracteres.")
            .MaximumLength(50).WithMessage("O sobrenome pode ter no máximo 50 caracteres.");
    }

    public Func<object, string, Task<IEnumerable<string>>> ValidateValue => async (model, propertyName) =>
    {
        var result = await ValidateAsync(ValidationContext<UpdateUserProfileNames>.CreateWithOptions((UpdateUserProfileNames)model, x => x.IncludeProperties(propertyName)));
        if (result.IsValid)
            return Array.Empty<string>();
        return result.Errors.Select(e => e.ErrorMessage);
    };

}