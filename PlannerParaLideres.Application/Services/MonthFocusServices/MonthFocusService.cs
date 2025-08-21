using FluentValidation;
using Microsoft.AspNetCore.Identity;
using PlannerParaLideres.Domain.Entities;
using PlannerParaLideres.Domain.Entities.Focuses;
using PlannerParaLideres.Infrastructure.Persistence.UnitOfWork;
using PlannerParaLideres.Shared.DTOs.MonthFocusDtos;
using PlannerParaLideres.Shared.DTOs.PlannerTaskDtos;
using PlannerParaLideres.Shared.ResultPattern;
using System.Net;

namespace PlannerParaLideres.Application.Services.MonthFocusServices;

public class MonthFocusService : IMonthFocusService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<MonthFocusInputModel> _focusValidator;
    private readonly UserManager<AppUser> _userManager;

    public MonthFocusService(
        IUnitOfWork unitOfWork,
        IValidator<MonthFocusInputModel> focusValidator,
        UserManager<AppUser> userManager)
    {
        _unitOfWork = unitOfWork;
        _focusValidator = focusValidator;
        _userManager = userManager;
    }

    public async Task<Result<MonthFocusViewModel>> GetByIdAsync(Guid id, string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure<MonthFocusViewModel>("Invalid email or password", HttpStatusCode.Unauthorized);
        }

        var focusEntity = await _unitOfWork.MonthFocusRepository.GetByIdAsync(id, user.Id);
        if (focusEntity == null)
        {
            return Result.Failure<MonthFocusViewModel>("Focus not found", HttpStatusCode.NotFound);
        }

        var response = new MonthFocusViewModel
        {
            Id = focusEntity.Id,
            Title = focusEntity.Title,
            ReferenceDate = focusEntity.ReferenceDate,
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

    public async Task<Result<List<MonthFocusViewModel>>> GetAllByUserAsync(string email, DateTime referenceDate)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure<List<MonthFocusViewModel>>("Invalid email or password", HttpStatusCode.Unauthorized);
        }

        var focuses = await _unitOfWork.MonthFocusRepository.GetAllByUserAsync(user.Id, referenceDate);
        if (!focuses.Any())
        {
            return Result.Failure<List<MonthFocusViewModel>>("No focuses found", HttpStatusCode.NotFound);
        }

        var response = focuses.Select(f => new MonthFocusViewModel
        {
            Id = f.Id,
            Title = f.Title,
            ReferenceDate = f.ReferenceDate,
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

    public async Task<Result<MonthFocusViewModel>> CreateAsync(MonthFocusInputModel model, string email)
    {
        var validationResult = await _focusValidator.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return Result.Failure<MonthFocusViewModel>("Invalid input data", HttpStatusCode.BadRequest, errors);
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure<MonthFocusViewModel>("Invalid email or password", HttpStatusCode.Unauthorized);
        }

        var newFocus = new MonthFocus
        {
            Title = model.Title,
            ReferenceDate = model.ReferenceDate,
            UserId = user.Id
        }
        ;

        await _unitOfWork.MonthFocusRepository.AddAsync(newFocus);
        await _unitOfWork.SaveChangesAsync();

        var response = new MonthFocusViewModel
        {
            Id = newFocus.Id,
            Title = newFocus.Title,
            ReferenceDate = newFocus.ReferenceDate,
            PlannerTasks = new List<PlannerTaskViewModel>()
        };

        return Result.Success(response, HttpStatusCode.Created);
    }

    public async Task<Result> UpdateAsync(Guid id, MonthFocusInputModel model, string email)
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

        var focusEntity = await _unitOfWork.MonthFocusRepository.GetByIdAsync(id, user.Id);
        if (focusEntity == null)
        {
            return Result.Failure("Focus not found", HttpStatusCode.NotFound);
        }

        focusEntity.Title = model.Title;
        focusEntity.ReferenceDate = model.ReferenceDate;

        await _unitOfWork.MonthFocusRepository.UpdateAsync(focusEntity);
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

        var focusEntity = await _unitOfWork.MonthFocusRepository.GetByIdAsync(id, user.Id);
        if (focusEntity == null)
        {
            return Result.Failure("Focus not found", HttpStatusCode.NotFound);
        }

        focusEntity.Delete();

        await _unitOfWork.MonthFocusRepository.UpdateAsync(focusEntity);

        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Focus deleted successfully");
    }
}
