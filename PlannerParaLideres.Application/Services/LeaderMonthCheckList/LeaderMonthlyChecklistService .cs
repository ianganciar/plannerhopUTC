using FluentValidation;
using Microsoft.AspNetCore.Identity;
using PlannerParaLideres.Domain.Entities;
using PlannerParaLideres.Domain.Entities.CheckLists;
using PlannerParaLideres.Domain.Repositories;
using PlannerParaLideres.Infrastructure.Persistence.UnitOfWork;
using PlannerParaLideres.Shared.DTOs.LeaderMonthlyChecklistDtos;
using PlannerParaLideres.Shared.DTOs.PlannerTaskDtos;
using PlannerParaLideres.Shared.ResultPattern;
using System.Net;

namespace PlannerParaLideres.Application.Services.LeaderMonthCheckList;
public class LeaderMonthlyChecklistService : ILeaderMonthlyChecklistService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly UserManager<AppUser> _userManager;
    private readonly IValidator<AddChecklistItemInputModel> _validator;

    public LeaderMonthlyChecklistService(IUnitOfWork unitOfWork, UserManager<AppUser> userManager, IValidator<AddChecklistItemInputModel> validator)
    {
        _unitOfWork = unitOfWork;
        _userManager = userManager;
        _validator = validator;
    }

    public async Task<Result<LeaderMonthlyChecklistItemViewModel>> GetChecklistItemByIdAsync(Guid id, string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure<LeaderMonthlyChecklistItemViewModel>("Usuário não encontrado.", HttpStatusCode.Unauthorized);
        }

        var item = await _unitOfWork.LeaderMonthlyChecklistItemRepository.GetChecklistItemByIdAsync(id);

        if (item == null || item.UserId != user.Id)
        {
            return Result.Failure<LeaderMonthlyChecklistItemViewModel>("Item não encontrado ou sem permissão.");
        }

        var response = new LeaderMonthlyChecklistItemViewModel
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            IsCompleted = item.IsCompleted,
            ChecklistDate = item.ChecklistDate,
            IsPredefined = item.TemplateId.HasValue,
            PlannerTasks = item.PlannerTasks.Select(task => new PlannerTaskViewModel
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                StartDate = task.StartDateUtc,
                StartTime = task.StartTimeUtc,
                StartDateTime = task.StartDateTime,
                EndDateTime = task.EndDateTime,
                EndDate = task.EndDateUtc,
                EndTime = task.EndTime,
                AllDay = task.AllDay,
                IsCompleted = task.IsCompleted,
                Color = task.Color,
                Priority = (Shared.DTOs.PlannerTaskDtos.PriorityLevel)task.Priority,
                TaskType = (Shared.DTOs.PlannerTaskDtos.TaskTypeEnum)task.TaskType
            }).ToList()
        };

        return Result.Success(response);
    }


    public async Task<Result<List<LeaderMonthlyChecklistItemViewModel>>> GetUserChecklistForMonthAsync(string email, DateTime month)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure<List<LeaderMonthlyChecklistItemViewModel>>(
                "Usuário não encontrado.", HttpStatusCode.Unauthorized);
        }

        var userChecklist = await _unitOfWork.LeaderMonthlyChecklistItemRepository
            .GetUserChecklistForMonthAsync(user.Id, month);

        var templates = await _unitOfWork.LeaderMonthlyChecklistTemplateRepository
            .GetTemplatesForMonthAsync(month);

        var existingTemplateIds = userChecklist
            .Where(item => item.TemplateId.HasValue)
            .Select(item => item.TemplateId.Value)
            .ToHashSet();
        var newItems = templates
            .Where(template => !existingTemplateIds.Contains(template.Id))
            .Select(template => new LeaderMonthlyChecklistItem
            {
                Title = template.Title,
                Description = template.Description,
                ChecklistDate = template.ChecklistMonth,
                UserId = user.Id,
                IsCompleted = false,
                TemplateId = template.Id
            }).ToList();

        if (newItems.Any())
        {
            await _unitOfWork.LeaderMonthlyChecklistItemRepository.AddRangeAsync(newItems);
            await _unitOfWork.SaveChangesAsync();
            userChecklist.AddRange(newItems);
        }

        var response = userChecklist.Select(item => new LeaderMonthlyChecklistItemViewModel
        {
            Id = item.Id,
            Title = item.Title,
            Description = item.Description,
            IsCompleted = item.IsCompleted,
            ChecklistDate = item.ChecklistDate,
            IsPredefined = item.TemplateId.HasValue,
            PlannerTasks = item.PlannerTasks.Select(task => new PlannerTaskViewModel
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                StartDate = task.StartDateUtc,
                StartTime = task.StartTimeUtc,
                StartDateTime = task.StartDateTime,
                EndDateTime = task.EndDateTime,
                EndDate = task.EndDateUtc,
                EndTime = task.EndTime,
                AllDay = task.AllDay,
                IsCompleted = task.IsCompleted,
                Color = task.Color,
                Priority = (Shared.DTOs.PlannerTaskDtos.PriorityLevel)task.Priority,
                TaskType = (Shared.DTOs.PlannerTaskDtos.TaskTypeEnum)task.TaskType
            }).ToList()
        }).ToList();

        return Result.Success(response);
    }

    public async Task<Result> ToggleChecklistItemCompletionAsync(Guid itemId, string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure("Usuário não encontrado.", HttpStatusCode.Unauthorized);
        }

        var item = await _unitOfWork.LeaderMonthlyChecklistItemRepository.GetChecklistItemByIdAsync(itemId);
        if (item == null || item.UserId != user.Id)
        {
            return Result.Failure("Item não encontrado ou sem permissão.");
        }

        item.IsCompleted = !item.IsCompleted;

        await _unitOfWork.LeaderMonthlyChecklistItemRepository.UpdateChecklistItemAsync(item);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Status do item atualizado.");
    }

    public async Task<Result> AddUserChecklistItemAsync(AddChecklistItemInputModel model, string email)
    {
        var validationResult = await _validator.ValidateAsync(model);
        if (!validationResult.IsValid)
        {
            var errors = validationResult.Errors.Select(e => e.ErrorMessage).ToList();
            return Result.Failure("Dados inválidos.", HttpStatusCode.BadRequest, errors);
        }

        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure("Usuário não encontrado.", HttpStatusCode.Unauthorized);
        }

        var newItem = new LeaderMonthlyChecklistItem
        {
            Title = model.Title,
            Description = model.Description,
            ChecklistDate = model.ChecklistMonth,
            UserId = user.Id,
            IsCompleted = false,
            TemplateId = null 
        };

        await _unitOfWork.LeaderMonthlyChecklistItemRepository.AddChecklistItemAsync(newItem);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Item adicionado ao checklist.");
    }

    public async Task<Result> DeleteUserChecklistItemAsync(Guid itemId, string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure("Usuário não encontrado.", HttpStatusCode.Unauthorized);
        }

        var item = await _unitOfWork.LeaderMonthlyChecklistItemRepository.GetChecklistItemByIdAsync(itemId);
        if (item == null || item.UserId != user.Id)
        {
            return Result.Failure("Item não encontrado ou sem permissão.");
        }

        if (item.TemplateId.HasValue)
        {
            return Result.Failure("Itens predefinidos não podem ser removidos.");
        }

        item.Delete();

        await _unitOfWork.LeaderMonthlyChecklistItemRepository.UpdateChecklistItemAsync(item);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Item removido do checklist.");
    }

    public async Task<Result> UpdateChecklistItemAsync(Guid itemId, UpdateChecklistItemInputModel model, string email)
    {
        var user = await _userManager.FindByEmailAsync(email);
        if (user == null)
        {
            return Result.Failure("Usuário não encontrado.", HttpStatusCode.Unauthorized);
        }

        var item = await _unitOfWork.LeaderMonthlyChecklistItemRepository.GetChecklistItemByIdAsync(itemId);
        if (item == null || item.UserId != user.Id)
        {
            return Result.Failure("Item não encontrado ou sem permissão.");
        }

        item.Title = model.Title;

        await _unitOfWork.LeaderMonthlyChecklistItemRepository.UpdateChecklistItemAsync(item);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Item atualizado com sucesso.");
    }
}