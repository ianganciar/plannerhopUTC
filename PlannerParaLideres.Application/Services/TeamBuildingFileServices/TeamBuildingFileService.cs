using PlannerParaLideres.Domain.Entities.TeamBuilding;
using PlannerParaLideres.Infrastructure.Persistence.UnitOfWork;
using PlannerParaLideres.Shared.DTOs.TeamBuildingFileDtos;
using PlannerParaLideres.Shared.ResultPattern;
using PlannerParaLideres.Application.Services.BlobStorageServices;

namespace PlannerParaLideres.Application.Services.TeamBuildingFileServices;

public class TeamBuildingFileService : ITeamBuildingFileService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBlobStorageService _blobStorageService;

    public TeamBuildingFileService(IUnitOfWork unitOfWork, IBlobStorageService blobStorageService)
    {
        _unitOfWork = unitOfWork;
        _blobStorageService = blobStorageService;
    }

    public async Task<Result> UploadAsync(TeamBuildingFileInputModel model)
    {
        var fileName = $"{Guid.NewGuid()}.pdf";

        using var stream = model.File.OpenReadStream();
        var savedFileName = await _blobStorageService.UploadFileAsync(stream, fileName);

        var entity = new TeamBuildingFile
        {
            Title = model.Title,
            FilePath = savedFileName,
            ReferenceDate = model.ReferenceDate
        };

        await _unitOfWork.TeamBuildingFileRepository.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Arquivo salvo com sucesso.");
    }

    public async Task<Result<List<TeamBuildingFileViewModel>>> GetByMonthAsync(DateTime referenceDate)
    {
        var files = await _unitOfWork.TeamBuildingFileRepository.GetByMonthAsync(referenceDate);

        var result = files.Select(f => new TeamBuildingFileViewModel
        {
            Id = f.Id,
            Title = f.Title,
            ReferenceDate = f.ReferenceDate!.Value,
            FileUrl = _blobStorageService.GenerateSasUrl(f.FilePath)
        }).ToList();

        return Result.Success(result);
    }

    public async Task<Result> DeleteAsync(Guid id)
    {
        var entity = await _unitOfWork.TeamBuildingFileRepository.GetByIdAsync(id);
        if (entity == null)
            return Result.Failure("Arquivo não encontrado.");

        await _blobStorageService.DeleteFileAsync(entity.FilePath);
        _unitOfWork.TeamBuildingFileRepository.Delete(entity);
        await _unitOfWork.SaveChangesAsync();

        return Result.Success("Arquivo excluído com sucesso.");
    }
}
