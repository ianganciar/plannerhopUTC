using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.BaseServices;

public interface IBaseApiService
{
    Task<Result<TResponse>> GetAsync<TResponse>(string endpoint);
    Task<Result> PostAsync<TRequest>(string endpoint, TRequest data);
    Task<Result<TResponse>> PostWithResponseAsync<TRequest, TResponse>(string endpoint, TRequest data);
    Task<Result> PutAsync<TRequest>(string endpoint, TRequest data);
    Task<Result> DeleteAsync(string endpoint);
    Task<Result> PostMultipartAsync(string endpoint, MultipartFormDataContent content);
    public void ClearAuthorizationHeader();
    Task<Stream?> GetFileAsync(string endpoint);

}