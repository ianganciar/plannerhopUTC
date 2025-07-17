using FluentValidation;
using PlannerParaLideres.Shared.DTOs.TipDtos;

namespace PlannerParaLideres.Shared.Validators.TipValidator;
public class TipInputModelValidator : AbstractValidator<TipInputModel>
{
    public TipInputModelValidator()
    {
        RuleFor(t => t.Title)
            .NotEmpty().WithMessage("Title is required")
            .MaximumLength(200).WithMessage("Title must be at most 200 characters");

        RuleFor(t => t.ReferenceDate)
            .NotEmpty().WithMessage("ReferenceDate is required");

        RuleFor(t => t.TipType)
            .IsInEnum().WithMessage("Invalid TipType");
    }
}