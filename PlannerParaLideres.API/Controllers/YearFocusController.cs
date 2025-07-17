using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlannerParaLideres.Application.Services.YearFocusServices;
using PlannerParaLideres.Shared.DTOs.ErrorDtos;
using PlannerParaLideres.Shared.DTOs.YearFocusDtos;
using System.Security.Claims;

namespace PlannerParaLideres.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class YearFocusController : Controller
{
    private readonly IYearFocusService _yearFocusService;

    public YearFocusController(IYearFocusService yearFocusService)
    {
        _yearFocusService = yearFocusService;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] YearFocusInputModel model)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _yearFocusService.CreateAsync(model, userEmail);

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

        var result = await _yearFocusService.GetByIdAsync(id, userEmail);

        return result.IsSuccess
            ? Ok(result.Value)
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] int referenceYear)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _yearFocusService.GetAllByUserAsync(userEmail, referenceYear);

        return result.IsSuccess
            ? Ok(result.Value)
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] YearFocusInputModel model)
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
        {
            return Unauthorized();
        }

        var result = await _yearFocusService.UpdateAsync(id, model, userEmail);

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

        var result = await _yearFocusService.DeleteAsync(id, userEmail);

        return result.IsSuccess
            ? Ok()
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }
}
