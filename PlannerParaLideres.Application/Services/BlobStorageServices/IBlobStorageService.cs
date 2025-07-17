namespace PlannerParaLideres.Application.Services.BlobStorageServices;
public interface IBlobStorageService
{
    Task<string> UploadFileAsync(Stream fileStream, string fileName);
    string GenerateSasUrl(string fileName, int expiresInMinutes = 60);
    Task DeleteFileAsync(string fileName);

}