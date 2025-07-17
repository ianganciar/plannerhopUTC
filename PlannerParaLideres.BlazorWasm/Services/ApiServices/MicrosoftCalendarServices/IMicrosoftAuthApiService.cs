using PlannerParaLideres.Shared.DTOs.MicrosoftCalendarDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.MicrosoftCalendarServices;


public interface IMicrosoftAuthApiService
{
    Task<Result<MicrosoftAuthUrlDto>> GetMicrosoftAuthUrlAsync();
    Task<Result<MicrosoftConnectionStatusDto>> GetConnectionStatusAsync();
    Task<Result> DisconnectMicrosoftAccountAsync();
}