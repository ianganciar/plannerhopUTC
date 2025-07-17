using FluentValidation;
using PlannerParaLideres.Shared.DTOs.DayFocusDtos;

namespace PlannerParaLideres.Shared.Validators.DayFocusValidators;

public class DayFocusInputModelValidator : AbstractValidator<DayFocusInputModel>
{
    public DayFocusInputModelValidator()
    {
        RuleFor(e => e.Title)
            .NotEmpty().WithMessage("O título é obrigatório.")
            .MaximumLength(100).WithMessage("O título não pode ter mais de 100 caracteres.");

        RuleFor(e => e.ReferenceDate)
            .NotNull().WithMessage("A data de referência é obrigatória.")
            .LessThanOrEqualTo(DateTime.UtcNow)
            .WithMessage("A data de referência não pode ser no futuro.");
    }

    public Func<object, string, Task<IEnumerable<string>>> ValidateValue => async (model, propertyName) =>
    {
        var result = await ValidateAsync(ValidationContext<DayFocusInputModel>.CreateWithOptions(
            (DayFocusInputModel)model, x => x.IncludeProperties(propertyName)
        ));
        return result.IsValid ? Array.Empty<string>() : result.Errors.Select(e => e.ErrorMessage);
    };
}
