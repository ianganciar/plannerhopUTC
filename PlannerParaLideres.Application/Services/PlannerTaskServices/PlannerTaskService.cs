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
using TaskTypeEnum = PlannerParaLideres.Shared.DTOs.PlannerTaskDtos.TaskTypeEnum;

namespace PlannerParaLideres.Application.Services.PlannerTaskServices;

public class PlannerTaskService : IPlannerTaskService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IValidator<PlannerTaskInputModel> _taskValidator;
    private readonly UserManager<AppUser> _userManager;
    private readonly IGoogleCalendarService _googleCalendarService;
    private readonly IMicrosoftCalendarService _microsoftCalendarService;

    public PlannerTaskService(
        IUnitOfWork unitOfWork,
        IValidator<PlannerTaskInputModel> taskValidator,
        UserManager<AppUser> userManager,
        IGoogleCalendarService googleCalendarService,
        IMicrosoftCalendarService microsoftCalendarService)
    {
        _unitOfWork = unitOfWork;
        _taskValidator = taskValidator;
        _userManager = userManager;
        _googleCalendarService = googleCalendarService;
        _microsoftCalendarService = microsoftCalendarService;
    }

    public async Task<Result<PlannerTaskViewModel>> GetByIdAsync(Guid id, string email, string timeZone = "America/Sao_Paulo")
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
                HttpStatusCode.NotFound);

        var response = ConvertToViewModel(taskEntity, timeZone);
        return Result.Success(response);
    }

    public async Task<Result<List<PlannerTaskViewModel>>> GetAllAsync(
        string email,
        DateTime startDate,
        DateTime endDate,
        TaskTypeEnum? taskType = null,
        string timeZone = "America/Sao_Paulo")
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

        // Validar timezone
        TimeZoneInfo timeZoneInfo;
        try
        {
            timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(timeZone);
        }
        catch
        {
            return Result.Failure<List<PlannerTaskViewModel>>(
                "Invalid timezone",
                HttpStatusCode.BadRequest);
        }

        // SINCRONIZAR COM CALENDÁRIOS EXTERNOS
        await _googleCalendarService.SyncEventsFromGoogleCalendarAsync(user);
        await _microsoftCalendarService.SyncEventsFromMicrosoftCalendarAsync(user);

        // Converter datas locais para UTC para consulta no banco
        var startDateUtc = TimeZoneInfo.ConvertTimeToUtc(
            DateTime.SpecifyKind(startDate.Date, DateTimeKind.Unspecified),
            timeZoneInfo);
        var endDateUtc = TimeZoneInfo.ConvertTimeToUtc(
            DateTime.SpecifyKind(endDate.Date.AddDays(1).AddTicks(-1), DateTimeKind.Unspecified),
            timeZoneInfo);

        // Converter DTO enum para Domain enum se necessário
        Domain.Entities.Tasks.TaskTypeEnum? domainTaskType = null;
        if (taskType.HasValue)
        {
            domainTaskType = (Domain.Entities.Tasks.TaskTypeEnum)taskType.Value;
        }

        var tasks = await _unitOfWork.PlannerTaskRepository.GetAllAsync(
            user.Id,
            startDateUtc,
            endDateUtc,
            domainTaskType);

        if (tasks.Count == 0)
        {
            return Result.Success(new List<PlannerTaskViewModel>());
        }

        // Converter para ViewModels com dados locais
        var response = tasks.Select(task => ConvertToViewModel(task, timeZone)).ToList();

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

        // Garantir timezone padrão se não fornecido
        var timeZone = string.IsNullOrEmpty(model.TimeZone) ? "America/Sao_Paulo" : model.TimeZone;

        // Criar tarefa com dados locais (serão convertidos para UTC internamente)
        var newTask = new PlannerTask(
            title: model.Title,
            description: model.Description,
            color: model.Color,
            isCompleted: model.IsCompleted,
            priority: (Domain.Entities.Tasks.PriorityLevel)model.Priority,
            startDateLocal: model.StartDate,
            endDateLocal: model.EndDate,
            startTimeLocal: model.StartTime,
            endTimeLocal: model.EndTime,
            allDay: model.AllDay,
            userId: user.Id,
            taskType: (Domain.Entities.Tasks.TaskTypeEnum)model.TaskType,
            userTimeZone: timeZone,
            monthFocusId: model.MonthFocusId,
            yearFocusId: model.YearFocusId,
            leaderMonthlyChecklistItemId: model.LeaderMonthlyChecklistItemId
        );

        await _unitOfWork.PlannerTaskRepository.AddAsync(newTask);
        await _unitOfWork.SaveChangesAsync();

        // Sincronizar com calendários externos
        await _googleCalendarService.CreateGoogleEventAsync(newTask, user);
        await _microsoftCalendarService.CreateMicrosoftEventAsync(newTask, user);

        // Converter para ViewModel com dados locais
        var createdTaskViewModel = ConvertToViewModel(newTask, timeZone);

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
            return Result.Failure("task not found", HttpStatusCode.NotFound);

        // Garantir timezone padrão se não fornecido
        var timeZone = string.IsNullOrEmpty(model.TimeZone) ? "America/Sao_Paulo" : model.TimeZone;

        // Atualizar detalhes básicos
        taskEntity.UpdateDetails(
            model.Title,
            model.Description,
            model.Color,
            (Domain.Entities.Tasks.PriorityLevel)model.Priority,
            (Domain.Entities.Tasks.TaskTypeEnum)model.TaskType);

        // Atualizar datas e horários (conversão para UTC acontece internamente)
        taskEntity.SetDatesAndTimes(
            model.StartDate,
            model.EndDate,
            model.StartTime,
            model.EndTime,
            model.AllDay,
            timeZone
        );

        taskEntity.SetCompletionStatus(model.IsCompleted);

        await _unitOfWork.PlannerTaskRepository.UpdateAsync(taskEntity);
        await _unitOfWork.SaveChangesAsync();

        // Sincronizar com calendários externos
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
            return Result.Failure("task not found", HttpStatusCode.NotFound);

        taskEntity.Delete();

        await _unitOfWork.PlannerTaskRepository.UpdateAsync(taskEntity);
        await _unitOfWork.SaveChangesAsync();

        // Remover dos calendários externos
        await _googleCalendarService.DeleteGoogleEventAsync(taskEntity, user);
        await _microsoftCalendarService.DeleteMicrosoftEventAsync(taskEntity, user);

        return Result.Success("task deleted successfully");
    }

    public async Task<Result<PaginatedPendingTasksViewModel>> GetPendingTasksPaginatedAsync(
        string email,
        int page,
        int pageSize,
        TaskTypeEnum? taskType = null,
        string timeZone = "America/Sao_Paulo")
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure<PaginatedPendingTasksViewModel>(
                "Invalid email or password",
                HttpStatusCode.Unauthorized);
        }

        // Converter DTO enum para Domain enum se necessário
        Domain.Entities.Tasks.TaskTypeEnum? domainTaskType = null;
        if (taskType.HasValue)
        {
            domainTaskType = (Domain.Entities.Tasks.TaskTypeEnum)taskType.Value;
        }

        var totalTasks = await _unitOfWork.PlannerTaskRepository.GetTotalPendingTasksCountAsync(
            user.Id,
            domainTaskType);

        var tasks = await _unitOfWork.PlannerTaskRepository.GetPendingTasksAsync(
            user.Id,
            page,
            pageSize,
            domainTaskType);

        var taskList = tasks.Select(task => ConvertToViewModel(task, timeZone)).ToList();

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
            return Result.Failure("task not found", HttpStatusCode.NotFound);

        taskEntity.Activate();

        await _unitOfWork.PlannerTaskRepository.RestoreAsync(taskEntity);
        await _unitOfWork.SaveChangesAsync();

        // Recriar nos calendários externos
        await _googleCalendarService.CreateGoogleEventAsync(taskEntity, user);
        await _microsoftCalendarService.CreateMicrosoftEventAsync(taskEntity, user);

        return Result.Success("task restored successfully");
    }

    // Método auxiliar para conversão de Entity para ViewModel
    private PlannerTaskViewModel ConvertToViewModel(PlannerTask task, string targetTimeZone = "America/Sao_Paulo")
    {
        return new PlannerTaskViewModel
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            StartDate = task.GetStartDateLocal(targetTimeZone),
            EndDate = task.GetEndDateLocal(targetTimeZone),
            StartTime = task.GetStartTimeLocal(targetTimeZone),
            EndTime = task.GetEndTimeLocal(targetTimeZone),
            StartDateTime = task.GetStartDateTimeLocal(targetTimeZone),
            EndDateTime = task.GetEndDateTimeLocal(targetTimeZone),
            AllDay = task.AllDay,
            IsCompleted = task.IsCompleted,
            Color = task.Color,
            Priority = (Shared.DTOs.PlannerTaskDtos.PriorityLevel)task.Priority,
            TaskType = (Shared.DTOs.PlannerTaskDtos.TaskTypeEnum)task.TaskType,
            TimeZone = targetTimeZone
        };
    }
}