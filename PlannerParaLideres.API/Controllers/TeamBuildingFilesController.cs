using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlannerParaLideres.Application.Services.TeamBuildingFileServices;
using PlannerParaLideres.Shared.DTOs.ErrorDtos;
using PlannerParaLideres.Shared.DTOs.TeamBuildingFileDtos;

namespace PlannerParaLideres.API.Controllers
{
    [ApiController]
    [Route("api/team-building")]
    [Authorize]
    public class TeamBuildingFilesController : ControllerBase
    {
        private readonly ITeamBuildingFileService _teamBuildingFileService;

        public TeamBuildingFilesController(ITeamBuildingFileService teamBuildingFileService)
        {
            _teamBuildingFileService = teamBuildingFileService;
        }

        /// <summary>
        /// Upload de um novo arquivo PDF com título e data de referência.
        /// </summary>

        [Authorize(Roles = "Admin")]
        [HttpPost("upload")]
        public async Task<IActionResult> UploadFile([FromForm] TeamBuildingFileInputModel model)
        {
            if (model.File == null || model.File.Length == 0)
                return BadRequest(new ErrorMessageDto { Message = "Nenhum arquivo enviado." });

            var result = await _teamBuildingFileService.UploadAsync(model);

            return result.IsSuccess
                ? Ok(result)
                : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
        }

        /// <summary>
        /// Obtém os arquivos de Team Building para um mês específico.
        /// </summary>
        [HttpGet()]
        public async Task<IActionResult> GetByMonth([FromQuery] DateTime date)
        {
            var result = await _teamBuildingFileService.GetByMonthAsync(date);

            return result.IsSuccess
                ? Ok(result.Value)
                : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
        }


        /// <summary>
        /// Exclui um arquivo de Team Building pelo ID.
        /// </summary>
        [Authorize(Roles = "Admin")]
        [HttpDelete("{id:guid}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var result = await _teamBuildingFileService.DeleteAsync(id);

            return result.IsSuccess
                ? Ok(result)
                : StatusCode((int)result.StatusCode, new ErrorMessageDto { Message = result.Error });
        }

    }
}
