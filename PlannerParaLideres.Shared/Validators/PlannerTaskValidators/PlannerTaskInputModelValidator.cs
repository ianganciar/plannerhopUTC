using FluentValidation;
using PlannerParaLideres.Shared.DTOs.PlannerTaskDtos;

namespace PlannerParaLideres.Shared.Validators.PlannerTaskValidators;

public class PlannerTaskInputModelValidator : AbstractValidator<PlannerTaskInputModel>
{
    public PlannerTaskInputModelValidator()
    {
        RuleFor(e => e.Title)
            .NotEmpty().WithMessage("O título é obrigatório.")
            .MaximumLength(100).WithMessage("O título não pode ter mais de 100 caracteres.");

        RuleFor(e => e.StartDate)
            .NotNull().WithMessage("A data de início é obrigatória.");

        RuleFor(e => e.TimeZone)
            .NotEmpty().WithMessage("O fuso horário é obrigatório.")
            .Must(BeValidTimeZone).WithMessage("Fuso horário inválido.");

        RuleFor(e => e.StartTime)
            .NotNull().WithMessage("O horário de início é obrigatório.")
            .Unless(e => e.AllDay).WithMessage("O horário de início não é necessário para eventos de dia inteiro.");

        RuleFor(e => e.EndDate)
            .GreaterThanOrEqualTo(e => e.StartDate)
            .When(e => e.EndDate.HasValue)
            .WithMessage("A data de fim deve ser maior ou igual à data de início.");

        RuleFor(e => e.EndTime)
            .Must((e, endTime) =>
            {
                if (!e.EndDate.HasValue || !endTime.HasValue || e.AllDay)
                    return true;

                var startDateTime = e.StartDate.Add(e.StartTime ?? TimeSpan.Zero);
                var endDateTime = e.EndDate.Value.Add(endTime.Value);

                return startDateTime <= endDateTime;
            })
            .When(e => e.EndDate.HasValue && e.EndTime.HasValue && !e.AllDay)
            .WithMessage("A data e horário de fim devem ser iguais ou depois da data e horário de início.");

        RuleFor(e => e.Description)
            .MaximumLength(1000).WithMessage("A descrição não pode ter mais de 1000 caracteres.");

        RuleFor(e => e.Color)
            .NotEmpty().WithMessage("A cor é obrigatória.")
            .Matches("^#[0-9A-Fa-f]{6}$").WithMessage("A cor deve estar no formato hexadecimal (ex: #FFFFFF).");

        RuleFor(e => e.TaskType)
            .IsInEnum().WithMessage("O tipo de tarefa selecionado é inválido.");

        RuleFor(e => e.AllDay)
            .Equal(false)
            .When(e => e.TaskType == TaskTypeEnum.CoffeeBreak || e.TaskType == TaskTypeEnum.Acknowledge)
            .WithMessage("Coffee Meetings e Atos de Validar não podem ser eventos de dia inteiro.");

        RuleFor(e => e.StartTime)
            .NotNull()
            .When(e => e.TaskType == TaskTypeEnum.CoffeeBreak || e.TaskType == TaskTypeEnum.Acknowledge)
            .WithMessage("O horário de início é obrigatório para Coffee Meetings e Atos de Validar.");

        RuleFor(e => e.EndTime)
            .NotNull()
            .When(e => e.TaskType == TaskTypeEnum.CoffeeBreak || e.TaskType == TaskTypeEnum.Acknowledge)
            .WithMessage("O horário de fim é obrigatório para Coffee Meetings e Atos de Validar.");
    }

    private bool BeValidTimeZone(string timeZone)
    {
        try
        {
            TimeZoneInfo.FindSystemTimeZoneById(timeZone);
            return true;
        }
        catch
        {
            return false;
        }
    }

    public Func<object, string, Task<IEnumerable<string>>> ValidateValue => async (model, propertyName) =>
    {
        var result = await ValidateAsync(ValidationContext<PlannerTaskInputModel>.CreateWithOptions(
            (PlannerTaskInputModel)model, x => x.IncludeProperties(propertyName)
        ));
        return result.IsValid ? Array.Empty<string>() : result.Errors.Select(e => e.ErrorMessage);
    };
}