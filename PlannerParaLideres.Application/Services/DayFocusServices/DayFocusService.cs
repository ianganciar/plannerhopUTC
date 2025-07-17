using FluentValidation;
using Microsoft.AspNetCore.Identity;
using PlannerParaLideres.Domain.Entities;
using PlannerParaLideres.Domain.Entities.Focuses;
using PlannerParaLideres.Infrastructure.Persistence.UnitOfWork;
using PlannerParaLideres.Shared.DTOs.DayFocusDtos;
using PlannerParaLideres.Shared.ResultPattern;
using System.Net;

namespace PlannerParaLideres.Application.Services.DayFocusServices;

public class DayFocusService : IDayFocusService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<DayFocusInputModel> _focusValidator;
    private readonly UserManager<AppUser> _userManager;

    public DayFocusService(
        IUnitOfWork unitOfWork,
        IValidator<DayFocusInputModel> focusValidator,
        UserManager<AppUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _focusValidator = focusValidator;
        _userManager = userManager;
    }

    public async Task<Result<DayFocusViewModel>> GetByIdAsync(Guid id, string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure<DayFocusViewModel>("Invalid email or password", HttpStatusCode.Unauthorized);
        }

        var focusEntity = await _unitOfWork.DayFocusRepository.GetByIdAsync(id, user.Id);
        if (focusEntity == null)
        {
            return Result.Failure<DayFocusViewModel>("Focus not found", HttpStatusCode.NotFound);
        }

        var response = new DayFocusViewModel
        {
            Id = focusEntity.Id,
            Title = focusEntity.Title,
            ReferenceDate = focusEntity.ReferenceDate
        };

        return Result.Success(response);
    }

    public async Task<Result<DayFocusViewModel>> GetByDateAsync(DateTime date, string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure<DayFocusViewModel>("Invalid email or password", HttpStatusCode.Unauthorized);
        }

        var focusEntity = await _unitOfWork.DayFocusRepository.GetByDateAsync(date, user.Id);
        if (focusEntity == null)
        {
            return Result.Failure<DayFocusViewModel>("No focus found for this date", HttpStatusCode.NotFound);
        }

        var response = new DayFocusViewModel
        {
            Id = focusEntity.Id,
            Title = focusEntity.Title,
            ReferenceDate = focusEntity.ReferenceDate
        };

        return Result.Success(response);
    }

    public async Task<Result<DayFocusViewModel>> CreateOrUpdateAsync(DayFocusInputModel model, string email)
    {
        var validationResult = await _focusValidator.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return Result.Failure<DayFocusViewModel>("Invalid input data", HttpStatusCode.BadRequest, errors);
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure<DayFocusViewModel>("Invalid email or password", HttpStatusCode.Unauthorized);
        }

        var existingFocus = await _unitOfWork.DayFocusRepository.GetByDateAsync(model.ReferenceDate, user.Id);

        if (existingFocus is not null)
        {
            // Atualizar o foco do dia existente
            existingFocus.Title = model.Title;
            await _unitOfWork.DayFocusRepository.UpdateAsync(existingFocus);
            await _unitOfWork.SaveChangesAsync();

            return Result.Success(new DayFocusViewModel
            {
                Id = existingFocus.Id,
                Title = existingFocus.Title,
                ReferenceDate = existingFocus.ReferenceDate
            });
        }

        // Criar um novo foco do dia se ainda não existir
        var newFocus = new DayFocus
        {
            Title = model.Title,
            ReferenceDate = model.ReferenceDate,
            UserId = user.Id
        };

        await _unitOfWork.DayFocusRepository.AddAsync(newFocus);
        await _unitOfWork.SaveChangesAsync();

        var response = new DayFocusViewModel
        {
            Id = newFocus.Id,
            Title = newFocus.Title,
            ReferenceDate = newFocus.ReferenceDate
        };

        return Result.Success(response, HttpStatusCode.Created);
    }

    public async Task<Result> DeleteAsync(Guid id, string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure("Invalid email or password", HttpStatusCode.Unauthorized);
        }

        var focusEntity = await _unitOfWork.DayFocusRepository.DeleteAsync(id, user.Id);

        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Focus deleted successfully");
    }
}
