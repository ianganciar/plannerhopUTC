using PlannerParaLideres.Shared.DTOs.GoogleCalendarDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.GoogleCalendarServices;
public interface IGoogleAuthApiService
{
    Task<Result<GoogleAuthUrlDto>> GetGoogleAuthUrlAsync();
    Task<Result<GoogleConnectionStatusDto>> GetConnectionStatusAsync();
    Task<Result> DisconnectGoogleAccountAsync();
}