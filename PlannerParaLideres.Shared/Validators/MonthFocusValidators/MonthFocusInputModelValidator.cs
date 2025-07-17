using FluentValidation;
using PlannerParaLideres.Shared.DTOs.MonthFocusDtos;

namespace PlannerParaLideres.Shared.Validators.MonthFocusValidators;

public class MonthFocusInputModelValidator : AbstractValidator<MonthFocusInputModel>
{
    public MonthFocusInputModelValidator()
    {
        RuleFor(e => e.Title)
            .NotEmpty().WithMessage("O título é obrigatório.")
            .MaximumLength(100).WithMessage("O título não pode ter mais de 100 caracteres.");

        RuleFor(e => e.ReferenceDate)
            .NotNull().WithMessage("A data de referência é obrigatória.")
            .LessThanOrEqualTo(DateTime.UtcNow.AddMonths(12))
            .WithMessage("A data de referência não pode ser superior a 12 meses a partir de hoje.");
    }

    public Func<object, string, Task<IEnumerable<string>>> ValidateValue => async (model, propertyName) =>
    {
        var result = await ValidateAsync(ValidationContext<MonthFocusInputModel>.CreateWithOptions(
            (MonthFocusInputModel)model, x => x.IncludeProperties(propertyName)
        ));
        return result.IsValid ? Array.Empty<string>() : result.Errors.Select(e => e.ErrorMessage);
    };
}
