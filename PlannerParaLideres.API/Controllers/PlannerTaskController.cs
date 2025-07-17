using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlannerParaLideres.Application.Services.PlannerTaskServices;
using PlannerParaLideres.Domain.Entities.Tasks;
using PlannerParaLideres.Shared.DTOs.ErrorDtos;
using PlannerParaLideres.Shared.DTOs.PlannerTaskDtos;
using System.Security.Claims;

namespace PlannerParaLideres.API.Controllers;
[ApiController]
[Route("api/[controller]")]
[Authorize]
public class PlannerTaskController : Controller
{
    private readonly IPlannerTaskService _plannerTaskService;

    public PlannerTaskController(IPlannerTaskService plannerTaskService)
    {
        _plannerTaskService = plannerTaskService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] PlannerTaskInputModel model)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _plannerTaskService.CreateAsync(model, userEmail);

        return result.IsSuccess
            ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error, Details = result.ErrorDetails });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }
        var result = await _plannerTaskService.GetByIdAsync(id, userEmail);

        return result.IsSuccess
            ? Ok(result.Value)
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] Shared.DTOs.PlannerTaskDtos.TaskTypeEnum? taskType = null)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _plannerTaskService.GetAllAsync(userEmail, startDate, endDate,taskType);

        return result.IsSuccess
            ? Ok(result.Value)
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] PlannerTaskInputModel model)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _plannerTaskService.UpdateAsync(id, model, userEmail);

        return result.IsSuccess
            ? Ok()
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error, Details = result.ErrorDetails });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _plannerTaskService.DeleteAsync(id, userEmail);

        return result.IsSuccess
            ? Ok()
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }

    [HttpGet("pending")]
    public async Task<IActionResult> GetPendingTasks([FromQuery] int page = 1, [FromQuery] int pageSize = 10, [FromQuery] Shared.DTOs.PlannerTaskDtos.TaskTypeEnum? taskType = null)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _plannerTaskService.GetPendingTasksPaginatedAsync(userEmail, page, pageSize,taskType);

        return result.IsSuccess
            ? Ok(result.Value)
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }

    [HttpPut("restore/{id}")]
    public async Task<IActionResult> Restore(Guid id)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _plannerTaskService.RestoreAsync(id, userEmail);

        return result.IsSuccess
            ? Ok()
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }

}
