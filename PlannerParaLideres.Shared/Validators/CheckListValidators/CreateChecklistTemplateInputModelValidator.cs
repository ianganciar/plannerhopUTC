using FluentValidation;
using PlannerParaLideres.Shared.DTOs.LeaderMonthlyChecklistDtos;

namespace PlannerParaLideres.Shared.Validators.CheckListValidators;
public class CreateChecklistTemplateInputModelValidator : AbstractValidator<CreateChecklistTemplateInputModel>
{
    public CreateChecklistTemplateInputModelValidator()
    {
        RuleFor(e => e.Title)
           .NotEmpty().WithMessage("O título é obrigatório.")
           .MaximumLength(100).WithMessage("O título não pode ter mais de 100 caracteres.");

        RuleFor(e => e.Description)
           .MaximumLength(500).WithMessage("A descrição não pode ter mais de 500 caracteres.")
           .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(e => e.ChecklistMonth)
            .NotNull().WithMessage("O mês do checklist é obrigatório.")
            .Must(BeValidMonth).WithMessage("O mês deve ser superior ao mês atual.");

    }

    private bool BeValidMonth(DateTime? date)
    {
        return date?.Year >= DateTime.UtcNow.Year;
    }

    public Func<object, string, Task<IEnumerable<string>>> ValidateValue => async (model, propertyName) =>
    {
        var result = await ValidateAsync(ValidationContext<CreateChecklistTemplateInputModel>.CreateWithOptions(
            (CreateChecklistTemplateInputModel)model, x => x.IncludeProperties(propertyName)));

        return result.IsValid ? Array.Empty<string>() : result.Errors.Select(e => e.ErrorMessage);
    };
}