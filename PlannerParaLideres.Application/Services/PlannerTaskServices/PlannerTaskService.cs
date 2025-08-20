using FluentValidation;
using Microsoft.AspNetCore.Identity;
using PlannerParaLideres.Application.Services.GoogleCalendarServices;
using PlannerParaLideres.Application.Services.MicrosoftCalendarServices;
using PlannerParaLideres.Domain.Entities;
using PlannerParaLideres.Domain.Entities.Tasks;
using PlannerParaLideres.Infrastructure.Persistence.UnitOfWork;
using PlannerParaLideres.Shared.DTOs.PlannerTaskDtos;
using PlannerParaLideres.Shared.ResultPattern;
using System.Net;

namespace PlannerParaLideres.Application.Services.PlannerTaskServices;
public class PlannerTaskService : IPlannerTaskService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<PlannerTaskInputModel> _taskValidator;
    private readonly UserManager<AppUser> _userManager;
    private readonly IGoogleCalendarService _googleCalendarService;
    private readonly IMicrosoftCalendarService _microsoftCalendarService;

    public PlannerTaskService(IUnitOfWork unitOfWork, IValidator<PlannerTaskInputModel> taskValidator, UserManager<AppUser> userManager, IGoogleCalendarService googleCalendarService, IMicrosoftCalendarService microsoftCalendarService)
    {
        _unitOfWork = unitOfWork;
        _taskValidator = taskValidator;
        _userManager = userManager;
        _googleCalendarService = googleCalendarService;
        _microsoftCalendarService = microsoftCalendarService;
    }

    public async Task<Result<PlannerTaskViewModel>> GetByIdAsync(Guid id, string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure<PlannerTaskViewModel>(
                "Invalid email or password",
                HttpStatusCode.Unauthorized);
        }

        var taskEntity = await _unitOfWork.PlannerTaskRepository.GetByIdAsync(id, user.Id);

        if (taskEntity == null)
            return Result.Failure<PlannerTaskViewModel>(
                "task not found",
                HttpStatusCode.BadRequest);

        var response = new PlannerTaskViewModel
        {
            Id = taskEntity.Id,
            Title = taskEntity.Title,
            Description = taskEntity.Description,
            StartDate = taskEntity.StartDate,
            StartTime = taskEntity.StartTime,
            StartDateTime = taskEntity.StartDateTime,
            EndDateTime = taskEntity.EndDateTime,
            EndDate = taskEntity.EndDate,
            EndTime = taskEntity.EndTime,
            AllDay = taskEntity.AllDay,
            IsCompleted = taskEntity.IsCompleted,
            Color = taskEntity.Color,
            Priority = (Shared.DTOs.PlannerTaskDtos.PriorityLevel)taskEntity.Priority,
            TaskType = (Shared.DTOs.PlannerTaskDtos.TaskTypeEnum)taskEntity.TaskType
        };

        return Result.Success(response);
    }

    public async Task<Result<List<PlannerTaskViewModel>>> GetAllAsync(string email, DateTime startDate, DateTime endDate, Shared.DTOs.PlannerTaskDtos.TaskTypeEnum? taskType = null)
    {
        if (startDate > endDate)
        {
            return Result.Failure<List<PlannerTaskViewModel>>(
                "Start date cannot be later than end date",
                HttpStatusCode.BadRequest);
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure<List<PlannerTaskViewModel>>(
                "Invalid email or password",
                HttpStatusCode.Unauthorized);
        }

        // SINCRONIZAR COM GOOGLE CALENDAR
        await _googleCalendarService.SyncEventsFromGoogleCalendarAsync(user);
        await _microsoftCalendarService.SyncEventsFromMicrosoftCalendarAsync(user);


        var tasks = await _unitOfWork.PlannerTaskRepository.GetAllAsync(user.Id, startDate, endDate, (Domain.Entities.Tasks.TaskTypeEnum?)taskType);

        if (tasks.Count == 0)
        {
            return Result.Failure<List<PlannerTaskViewModel>>(
                "No tasks found",
                HttpStatusCode.BadRequest);
        }

        var response = tasks.Select(taskEntity => new PlannerTaskViewModel
        {
            Id = taskEntity.Id,
            Title = taskEntity.Title,
            Description = taskEntity.Description,
            StartDate = taskEntity.StartDate,
            StartTime = taskEntity.StartTime,
            StartDateTime = taskEntity.StartDateTime,
            EndDateTime = taskEntity.EndDateTime,
            EndDate = taskEntity.EndDate,
            EndTime = taskEntity.EndTime,
            AllDay = taskEntity.AllDay,
            IsCompleted = taskEntity.IsCompleted,
            Color = taskEntity.Color,
            Priority =(Shared.DTOs.PlannerTaskDtos.PriorityLevel)taskEntity.Priority,
            TaskType = (Shared.DTOs.PlannerTaskDtos.TaskTypeEnum)taskEntity.TaskType
        }).ToList();

        return Result.Success(response);
    }

    public async Task<Result<PlannerTaskViewModel>> CreateAsync(PlannerTaskInputModel model, string email)
    {
        var validationResult = await _taskValidator.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return Result.Failure<PlannerTaskViewModel>("Invalid input data", HttpStatusCode.BadRequest, errors);
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure<PlannerTaskViewModel>(
                "Invalid email or password",
                HttpStatusCode.Unauthorized);
        }

        var newTask = new PlannerTask(
           title: model.Title,
           description: model.Description,
           color: model.Color,
           isCompleted: model.IsCompleted,
           priority: (Domain.Entities.Tasks.PriorityLevel)model.Priority,
           taskType: (Domain.Entities.Tasks.TaskTypeEnum)model.TaskType,
           startDate: model.StartDate,
           endDate: model.EndDate,
           startTime: model.StartTime,
           endTime: model.EndTime,
           allDay: model.AllDay,
           userId: user.Id,
           monthFocusId: model.MonthFocusId,
           yearFocusId: model.YearFocusId,
           leaderMonthlyChecklistItemId: model.LeaderMonthlyChecklistItemId
       );


        await _unitOfWork.PlannerTaskRepository.AddAsync(newTask);
        await _unitOfWork.SaveChangesAsync();
        
        await _googleCalendarService.CreateGoogleEventAsync(newTask, user);
        await _microsoftCalendarService.CreateMicrosoftEventAsync(newTask, user);

        var createdTaskViewModel = new PlannerTaskViewModel
        {
            Id = newTask.Id,
            Title = newTask.Title,
            Description = newTask.Description,
            StartDate = newTask.StartDate,
            EndDate = newTask.EndDate,
            StartTime = newTask.StartTime,
            EndTime = newTask.EndTime,
            StartDateTime = newTask.StartDateTime,
            EndDateTime = newTask.EndDateTime,
            AllDay = newTask.AllDay,
            Color = newTask.Color,
            IsCompleted = newTask.IsCompleted,
            Priority = (Shared.DTOs.PlannerTaskDtos.PriorityLevel)newTask.Priority,
            TaskType = (Shared.DTOs.PlannerTaskDtos.TaskTypeEnum)newTask.TaskType
        };

        return Result.Success(createdTaskViewModel, HttpStatusCode.Created);
    }
    public async Task<Result> UpdateAsync(Guid id, PlannerTaskInputModel model, string email)
    {
        var validationResult = await _taskValidator.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return Result.Failure("Invalid input data", HttpStatusCode.BadRequest, errors);
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure(
                "Invalid email or password",
                HttpStatusCode.Unauthorized);
        }

        var taskEntity = await _unitOfWork.PlannerTaskRepository.GetByIdAsync(id, user.Id);
        if (taskEntity == null)
            return Result.Failure("task not found", HttpStatusCode.BadRequest);

        taskEntity.UpdateDetails(model.Title, model.Description, model.Color, (Domain.Entities.Tasks.PriorityLevel)model.Priority,(Domain.Entities.Tasks.TaskTypeEnum)model.TaskType);
        taskEntity.SetDatesAndTimes(
            model.StartDate,
            model.EndDate,
            model.StartTime,
            model.EndTime,
            model.AllDay
        );
        taskEntity.SetCompletionStatus(model.IsCompleted);

        await _unitOfWork.PlannerTaskRepository.UpdateAsync(taskEntity);
        await _unitOfWork.SaveChangesAsync();

        await _googleCalendarService.UpdateGoogleEventAsync(taskEntity, user);
        await _microsoftCalendarService.UpdateMicrosoftEventAsync(taskEntity, user);

        return Result.Success("task updated successfully");
    }

    public async Task<Result> DeleteAsync(Guid id, string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure(
                "Invalid email or password",
                HttpStatusCode.Unauthorized);
        }

        var taskEntity = await _unitOfWork.PlannerTaskRepository.GetByIdAsync(id, user.Id);
        if (taskEntity == null)
            return Result.Failure("task not found", HttpStatusCode.BadRequest);

        taskEntity.Delete();

        await _unitOfWork.PlannerTaskRepository.UpdateAsync(taskEntity);
        await _unitOfWork.SaveChangesAsync();

        await _googleCalendarService.DeleteGoogleEventAsync(taskEntity, user);
        await _microsoftCalendarService.DeleteMicrosoftEventAsync(taskEntity, user);

        return Result.Success("task deleted successfully");
    }

    public async Task<Result<PaginatedPendingTasksViewModel>> GetPendingTasksPaginatedAsync(string email, int page, int pageSize, Shared.DTOs.PlannerTaskDtos.TaskTypeEnum? taskType = null)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure<PaginatedPendingTasksViewModel>(
                "Invalid email or password",
                HttpStatusCode.Unauthorized);
        }

        var totalTasks = await _unitOfWork.PlannerTaskRepository.GetTotalPendingTasksCountAsync(user.Id, (Domain.Entities.Tasks.TaskTypeEnum?)taskType);
        var tasks = await _unitOfWork.PlannerTaskRepository.GetPendingTasksAsync(user.Id, page, pageSize, (Domain.Entities.Tasks.TaskTypeEnum?)taskType);

        var taskList = tasks.Select(task => new PlannerTaskViewModel
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            StartDate = task.StartDate,
            EndDate = task.EndDate,
            StartTime = task.StartTime,
            EndTime = task.EndTime,
            StartDateTime = task.StartDateTime,
            EndDateTime = task.EndDateTime,
            AllDay = task.AllDay,
            Color = task.Color,
            IsCompleted = task.IsCompleted,
            Priority = (Shared.DTOs.PlannerTaskDtos.PriorityLevel)task.Priority,
            TaskType = (Shared.DTOs.PlannerTaskDtos.TaskTypeEnum)task.TaskType
        }).ToList();

        return Result.Success(new PaginatedPendingTasksViewModel
        {
            TotalCount = totalTasks,
            Tasks = taskList
        });
    }


    public async Task<Result> RestoreAsync(Guid id, string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure(
                "Invalid email or password",
                HttpStatusCode.Unauthorized);
        }

        var taskEntity = await _unitOfWork.PlannerTaskRepository.GetByIdIgnoringFiltersAsync(id, user.Id);
        if (taskEntity == null)
            return Result.Failure("task not found", HttpStatusCode.BadRequest);

        taskEntity.Activate();

        await _unitOfWork.PlannerTaskRepository.RestoreAsync(taskEntity);
        await _unitOfWork.SaveChangesAsync();

        await _googleCalendarService.CreateGoogleEventAsync(taskEntity, user);
        await _microsoftCalendarService.CreateMicrosoftEventAsync(taskEntity, user);
        return Result.Success("task restored successfully");
    }

}