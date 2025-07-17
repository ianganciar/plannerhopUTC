using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlannerParaLideres.Application.Services.LeaderMonthCheckList;
using PlannerParaLideres.Shared.DTOs.ErrorDtos;
using PlannerParaLideres.Shared.DTOs.LeaderMonthlyChecklistDtos;
using System.Net;

namespace PlannerParaLideres.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class LeaderMonthlyChecklistTemplateController : ControllerBase
{
    private readonly ILeaderMonthlyChecklistTemplateService _templateService;

    public LeaderMonthlyChecklistTemplateController(ILeaderMonthlyChecklistTemplateService templateService)
    {
        _templateService = templateService;
    }

    [HttpGet]
    public async Task<IActionResult> GetTemplatesForMonth([FromQuery] DateTime month)

    {
        var result = await _templateService.GetTemplatesForMonthAsync(month);

        return result.IsSuccess
            ? Ok(result.Value)
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateTemplate(Guid id, [FromBody] UpdateChecklistItemInputModel model)
    {
        var result = await _templateService.UpdateTemplateAsync(id, model);

        return result.IsSuccess
            ? Ok()
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }


    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateChecklistTemplateInputModel model)
    {
        var result = await _templateService.CreateTemplateAsync(model);

        return result.IsSuccess
            ? StatusCode((int)HttpStatusCode.Created, "Template criado com sucesso.")
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteTemplate(Guid id)
    {
        var result = await _templateService.DeleteTemplateAsync(id);

        return result.IsSuccess
            ? Ok()
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }

    [HttpPost("import")]
    public async Task<IActionResult> ImportTemplatesFromFile([FromForm] IFormFile file)
    {
        if (file == null || file.Length == 0)
            return BadRequest("No file uploaded.");

        var result = await _templateService.ProcessTemplatesFromFileAsync(file);

        return result.IsSuccess
            ? Ok(result)
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
    }

    [HttpGet("download-template")]
    public async Task<IActionResult> DownloadTemplate()
    {
        var fileBytes = await _templateService.GenerateExcelTemplateAsync();

        return File(
            fileBytes,
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "TemplateChecklistMensal.xlsx"
        );
    }


}