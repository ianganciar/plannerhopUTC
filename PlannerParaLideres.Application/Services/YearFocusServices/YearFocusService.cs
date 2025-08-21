using FluentValidation;
using Microsoft.AspNetCore.Identity;
using PlannerParaLideres.Domain.Entities;
using PlannerParaLideres.Domain.Entities.Focuses;
using PlannerParaLideres.Infrastructure.Persistence.UnitOfWork;
using PlannerParaLideres.Shared.DTOs.YearFocusDtos;
using PlannerParaLideres.Shared.DTOs.PlannerTaskDtos;
using PlannerParaLideres.Shared.ResultPattern;
using System.Net;

namespace PlannerParaLideres.Application.Services.YearFocusServices;

public class YearFocusService : IYearFocusService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<YearFocusInputModel> _focusValidator;
    private readonly UserManager<AppUser> _userManager;

    public YearFocusService(
        IUnitOfWork unitOfWork,
        IValidator<YearFocusInputModel> focusValidator,
        UserManager<AppUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _focusValidator = focusValidator;
        _userManager = userManager;
    }

    public async Task<Result<YearFocusViewModel>> GetByIdAsync(Guid id, string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure<YearFocusViewModel>("Invalid email or password", HttpStatusCode.Unauthorized);
        }

        var focusEntity = await _unitOfWork.YearFocusRepository.GetByIdAsync(id, user.Id);
        if (focusEntity == null)
        {
            return Result.Failure<YearFocusViewModel>("Focus not found", HttpStatusCode.NotFound);
        }

        var response = new YearFocusViewModel
        {
            Id = focusEntity.Id,
            Title = focusEntity.Title,
            ReferenceYear = focusEntity.ReferenceYear,
            PlannerTasks = focusEntity.PlannerTasks.Select(taskEntity => new PlannerTaskViewModel
            {
                Id = taskEntity.Id,
                Title = taskEntity.Title,
                Description = taskEntity.Description,
                StartDate = taskEntity.StartDateUtc,
                StartTime = taskEntity.StartTimeUtc,
                StartDateTime = taskEntity.StartDateTime,
                EndDateTime = taskEntity.EndDateTime,
                EndDate = taskEntity.EndDateUtc,
                EndTime = taskEntity.EndTime,
                AllDay = taskEntity.AllDay,
                IsCompleted = taskEntity.IsCompleted,
                Color = taskEntity.Color,
                Priority = (Shared.DTOs.PlannerTaskDtos.PriorityLevel)taskEntity.Priority,
                TaskType = (Shared.DTOs.PlannerTaskDtos.TaskTypeEnum)taskEntity.TaskType
            }).ToList()
        };

        return Result.Success(response);
    }

    public async Task<Result<List<YearFocusViewModel>>> GetAllByUserAsync(string email, int referenceYear)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure<List<YearFocusViewModel>>("Invalid email or password", HttpStatusCode.Unauthorized);
        }

        var focuses = await _unitOfWork.YearFocusRepository.GetAllByUserAsync(user.Id, referenceYear);
        if (!focuses.Any())
        {
            return Result.Failure<List<YearFocusViewModel>>("No focuses found", HttpStatusCode.NotFound);
        }

        var response = focuses.Select(f => new YearFocusViewModel
        {
            Id = f.Id,
            Title = f.Title,
            ReferenceYear = f.ReferenceYear,
            PlannerTasks = f.PlannerTasks.Select(taskEntity => new PlannerTaskViewModel
            {
                Id = taskEntity.Id,
                Title = taskEntity.Title,
                Description = taskEntity.Description,
                StartDate = taskEntity.StartDateUtc,
                StartTime = taskEntity.StartTimeUtc,
                StartDateTime = taskEntity.StartDateTime,
                EndDateTime = taskEntity.EndDateTime,
                EndDate = taskEntity.EndDateUtc,
                EndTime = taskEntity.EndTime,
                AllDay = taskEntity.AllDay,
                IsCompleted = taskEntity.IsCompleted,
                Color = taskEntity.Color,
                Priority = (Shared.DTOs.PlannerTaskDtos.PriorityLevel)taskEntity.Priority,
                TaskType = (Shared.DTOs.PlannerTaskDtos.TaskTypeEnum)taskEntity.TaskType
            }).ToList()
        }).ToList();

        return Result.Success(response);
    }

    public async Task<Result<YearFocusViewModel>> CreateAsync(YearFocusInputModel model, string email)
    {
        var validationResult = await _focusValidator.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return Result.Failure<YearFocusViewModel>("Invalid input data", HttpStatusCode.BadRequest, errors);
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure<YearFocusViewModel>("Invalid email or password", HttpStatusCode.Unauthorized);
        }

        var newFocus = new YearFocus
        {
            Title = model.Title,
            ReferenceYear = model.ReferenceYear,
            UserId = user.Id
        };

        await _unitOfWork.YearFocusRepository.AddAsync(newFocus);
        await _unitOfWork.SaveChangesAsync();

        var response = new YearFocusViewModel
        {
            Id = newFocus.Id,
            Title = newFocus.Title,
            ReferenceYear = newFocus.ReferenceYear,
            PlannerTasks = new List<PlannerTaskViewModel>()
        };

        return Result.Success(response, HttpStatusCode.Created);
    }

    public async Task<Result> UpdateAsync(Guid id, YearFocusInputModel model, string email)
    {
        var validationResult = await _focusValidator.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return Result.Failure("Invalid input data", HttpStatusCode.BadRequest, errors);
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure("Invalid email or password", HttpStatusCode.Unauthorized);
        }

        var focusEntity = await _unitOfWork.YearFocusRepository.GetByIdAsync(id, user.Id);
        if (focusEntity == null)
        {
            return Result.Failure("Focus not found", HttpStatusCode.NotFound);
        }

        focusEntity.Title = model.Title;
        focusEntity.ReferenceYear = model.ReferenceYear;

        await _unitOfWork.YearFocusRepository.UpdateAsync(focusEntity);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Focus updated successfully");
    }

    public async Task<Result> DeleteAsync(Guid id, string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure("Invalid email or password", HttpStatusCode.Unauthorized);
        }

        var focusEntity = await _unitOfWork.YearFocusRepository.GetByIdAsync(id, user.Id);
        if (focusEntity == null)
        {
            return Result.Failure("Focus not found", HttpStatusCode.NotFound);
        }

        focusEntity.Delete();

        await _unitOfWork.YearFocusRepository.UpdateAsync(focusEntity);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Focus deleted successfully");
    }
}
