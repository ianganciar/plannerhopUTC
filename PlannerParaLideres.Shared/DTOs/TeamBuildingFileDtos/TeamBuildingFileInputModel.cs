using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Http;

namespace PlannerParaLideres.Shared.DTOs.TeamBuildingFileDtos;
public class TeamBuildingFileInputModel
{
    public string Title { get; set; } = null!;
    public DateTime ReferenceDate { get; set; }
    public IFormFile File { get; set; } = null!;
}

public class TeamBuildingFileViewModel
{
    public Guid Id { get; set; }
    public string Title { get; set; } = null!;
    public string FileUrl { get; set; } = null!;
    public DateTime ReferenceDate { get; set; }
}

public class TeamBuildingFileUploadModel
{
    public string Title { get; set; } = string.Empty;
    public DateTime? ReferenceDate { get; set; }
    public IBrowserFile File { get; set; } = null!;
}