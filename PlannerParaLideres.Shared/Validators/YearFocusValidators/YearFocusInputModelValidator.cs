using FluentValidation;
using PlannerParaLideres.Shared.DTOs.YearFocusDtos;

namespace PlannerParaLideres.Shared.Validators.YearFocusValidators;

public class YearFocusInputModelValidator : AbstractValidator<YearFocusInputModel>
{
    public YearFocusInputModelValidator()
    {
        RuleFor(e => e.Title)
            .NotEmpty().WithMessage("O título é obrigatório.")
            .MaximumLength(100).WithMessage("O título não pode ter mais de 100 caracteres.");

        RuleFor(e => e.ReferenceYear)
            .NotNull().WithMessage("O ano de referência é obrigatório.")
            .InclusiveBetween(DateTime.UtcNow.Year, DateTime.UtcNow.Year + 5)
            .WithMessage("O ano de referência deve estar entre o ano atual e os próximos 5 anos.");
    }

    public Func<object, string, Task<IEnumerable<string>>> ValidateValue => async (model, propertyName) =>
    {
        var result = await ValidateAsync(ValidationContext<YearFocusInputModel>.CreateWithOptions(
            (YearFocusInputModel)model, x => x.IncludeProperties(propertyName)
        ));
        return result.IsValid ? Array.Empty<string>() : result.Errors.Select(e => e.ErrorMessage);
    };
}
