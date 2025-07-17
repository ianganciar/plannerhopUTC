using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlannerParaLideres.Application.Services.TipServices;
using PlannerParaLideres.Shared.DTOs.ErrorDtos;
using PlannerParaLideres.Shared.DTOs.TipDtos;

namespace PlannerParaLideres.API.Controllers
{
    [ApiController]
    [Route("api/tips")]
    [Authorize]
    public class TipsController : ControllerBase
    {
        private readonly ITipService _tipService;

        public TipsController(ITipService tipService)
        {
            _tipService = tipService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] DateTime startDate, [FromQuery] DateTime endDate, [FromQuery] TipTypeEnum tipType)
        {
            var result = await _tipService.GetAllAsync(startDate, endDate, tipType);

            return result.IsSuccess
          ? Ok(result.Value)
          : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _tipService.GetByIdAsync(id);

            return result.IsSuccess
          ? Ok(result.Value)
          : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] TipInputModel inputModel)
        {
            var result = await _tipService.CreateAsync(inputModel);

            return result.IsSuccess
          ? CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value)
          : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error, Details = result.ErrorDetails });
        }

        [HttpPost("import")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> ImportTipsFromFile([FromForm] IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Nenhum arquivo foi enviado.");

            var result = await _tipService.ProcessTipsFromFileAsync(file);

            return result.IsSuccess
         ? Ok(result)
         : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
        }

        [HttpGet("download-template")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DownloadTemplate()
        {
            var fileBytes = await _tipService.GenerateExcelTemplateAsync();

            return File(
                fileBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                "TemplateDicas.xlsx"
            );
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _tipService.DeleteAsync(id);

            return result.IsSuccess
            ? Ok()
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> UpdateTip(Guid id, [FromBody] TipInputModel inputModel)
        {
            var result = await _tipService.UpdateAsync(id, inputModel);

            return result.IsSuccess
            ? Ok()
            : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
        }
    }
}
