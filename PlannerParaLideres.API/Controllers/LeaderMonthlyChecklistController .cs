using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlannerParaLideres.Application.Services.LeaderMonthCheckList;
using PlannerParaLideres.Shared.DTOs.ErrorDtos;
using PlannerParaLideres.Shared.DTOs.LeaderMonthlyChecklistDtos;
using System.Net;
using System.Security.Claims;

namespace PlannerParaLideres.API.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class LeaderMonthlyChecklistController : ControllerBase
{
    private readonly ILeaderMonthlyChecklistService _checklistService;

    public LeaderMonthlyChecklistController(ILeaderMonthlyChecklistService checklistService)
    {
        _checklistService = checklistService;
    }

    [HttpGet]
    public async Task<IActionResult> GetUserChecklist([FromQuery] DateTime month)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _checklistService.GetUserChecklistForMonthAsync(userEmail, month);

        return result.IsSuccess
            ? Ok(result.Value)
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }

    [HttpGet("{itemId}")]
    public async Task<IActionResult> GetChecklistItemById(Guid itemId)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _checklistService.GetChecklistItemByIdAsync(itemId, userEmail);

        return result.IsSuccess
            ? Ok(result.Value)
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }


    [HttpPost]
    public async Task<IActionResult> AddChecklistItem([FromBody] AddChecklistItemInputModel model)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _checklistService.AddUserChecklistItemAsync(model, userEmail);

        return result.IsSuccess
            ? StatusCode((int)HttpStatusCode.Created, "Item adicionado ao checklist.")
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }


    [HttpPut("toggle-completion/{itemId}")]
    public async Task<IActionResult> ToggleChecklistItemCompletion(Guid itemId)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _checklistService.ToggleChecklistItemCompletionAsync(itemId, userEmail);

        return result.IsSuccess
            ? Ok()
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }

    [HttpDelete("{itemId}")]
    public async Task<IActionResult> DeleteChecklistItem(Guid itemId)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _checklistService.DeleteUserChecklistItemAsync(itemId, userEmail);

        return result.IsSuccess
            ? Ok("Item removido do checklist.")
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }

    [HttpPut("{itemId}")]
    public async Task<IActionResult> UpdateChecklistItem(Guid itemId, [FromBody] UpdateChecklistItemInputModel model)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _checklistService.UpdateChecklistItemAsync(itemId, model, userEmail);

        return result.IsSuccess
            ? Ok("Item atualizado com sucesso.")
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }
}