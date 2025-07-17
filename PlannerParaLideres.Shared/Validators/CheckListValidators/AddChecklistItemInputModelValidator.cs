using FluentValidation;
using PlannerParaLideres.Shared.DTOs.LeaderMonthlyChecklistDtos;

namespace PlannerParaLideres.Shared.Validators.CheckListValidators;
public class AddChecklistItemInputModelValidator : AbstractValidator<AddChecklistItemInputModel>
{
    public AddChecklistItemInputModelValidator()
    {
        RuleFor(e => e.Title)
            .NotEmpty().WithMessage("O título do item é obrigatório.")
            .MaximumLength(100).WithMessage("O título não pode ter mais de 100 caracteres.");

        RuleFor(e => e.Description)
            .MaximumLength(500).WithMessage("A descrição não pode ter mais de 500 caracteres.");

        RuleFor(e => e.ChecklistMonth)
            .NotNull().WithMessage("O mês do checklist é obrigatório.")
            .LessThanOrEqualTo(DateTime.UtcNow.AddMonths(12)).WithMessage("Não é possível adicionar um checklist para mais de 12 meses no futuro.")
            .GreaterThanOrEqualTo(DateTime.UtcNow.AddMonths(-6)).WithMessage("Não é possível adicionar um checklist para mais de 6 meses no passado.");
    }

    public Func<object, string, Task<IEnumerable<string>>> ValidateValue => async (model, propertyName) =>
    {
        var result = await ValidateAsync(ValidationContext<AddChecklistItemInputModel>.CreateWithOptions((AddChecklistItemInputModel)model, x => x.IncludeProperties(propertyName)));
        if (result.IsValid)
            return Array.Empty<string>();
        return result.Errors.Select(e => e.ErrorMessage);
    };
}