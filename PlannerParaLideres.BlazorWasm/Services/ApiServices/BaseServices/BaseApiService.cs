using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components;
using PlannerParaLideres.Shared.DTOs.ErrorDtos;
using PlannerParaLideres.Shared.ResultPattern;
using Polly;
using Polly.Extensions.Http;
using Polly.Timeout;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace PlannerParaLideres.BlazorWasm.Services.ApiServices.BaseServices;

public class BaseApiService : IBaseApiService
{
    private readonly HttpClient _httpClient;
    private readonly ILocalStorageService _localStorage;
    private readonly NavigationManager _navigation;

    private const string UnknownErrorMessage = "UnknownError.";
    private bool _isTokenSet = false;

    // Definir as políticas Polly para retry, timeout e circuit breaker
    private readonly AsyncPolicy<HttpResponseMessage> _retryPolicy;

    public BaseApiService(HttpClient httpClient, ILocalStorageService localStorage, NavigationManager navigation)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
        _navigation = navigation;

        // Definir Retry Policy (Tenta 3 vezes com espera exponencial)
        _retryPolicy = HttpPolicyExtensions
            .HandleTransientHttpError()
            .Or<TimeoutRejectedException>()
            .WaitAndRetryAsync(3, attempt => TimeSpan.FromSeconds(8 + Math.Pow(2, attempt)));

    }

    private async Task SetAuthorizationHeaderAsync()
    {
        if (_isTokenSet) return;

        var token = await _localStorage.GetItemAsync<string>("authToken");
        if (!string.IsNullOrEmpty(token))
        {
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);
            _isTokenSet = true;
        }
    }

    private async Task<HttpResponseMessage> SendRequestAsync(Func<Task<HttpResponseMessage>> httpRequest)
    {
        await SetAuthorizationHeaderAsync();

        var response = await _retryPolicy.ExecuteAsync(httpRequest);


        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            await HandleUnauthorizedAsync();
        }

        return response;
    }

    private async Task HandleUnauthorizedAsync()
    {
        await _localStorage.RemoveItemAsync("authToken");
        _isTokenSet = false;
        _navigation.NavigateTo("/login", true);
    }

    private static async Task<Result<TResponse>> ProcessResponseAsync<TResponse>(HttpResponseMessage response)
    {
        try
        {
            if (response.IsSuccessStatusCode)
            {
                if (response.Content.Headers.ContentLength == 0)
                    return Result<TResponse>.Failure("1.", response.StatusCode);

                var content = await response.Content.ReadAsStringAsync();
                if (TryDeserialize<TResponse>(content, out var data))
                    return Result<TResponse>.Success(data!);

                return Result<TResponse>.Failure("2.", response.StatusCode);
            }

            return await ProcessErrorAsync<TResponse>(response);
        }
        catch (Exception)
        {
            return Result<TResponse>.Failure("3", HttpStatusCode.InternalServerError);
        }
    }

    private static async Task<Result<TResponse>> ProcessErrorAsync<TResponse>(HttpResponseMessage response)
    {
        try
        {
            var content = await response.Content.ReadAsStringAsync();
            if (TryDeserialize<ErrorMessageDto>(content, out var errorContent))
            {
                return Result<TResponse>.Failure(
                    errorContent?.Message ?? UnknownErrorMessage,
                    response.StatusCode,
                    errorContent?.Details ?? []
                );
            }

            return Result<TResponse>.Failure("4.", response.StatusCode);
        }
        catch (Exception)
        {
            return Result<TResponse>.Failure($"5.", HttpStatusCode.InternalServerError);
        }
    }

    // Versão NÃO genérica para métodos que retornam Result sem TResponse
    private static async Task<Result> ProcessErrorAsync(HttpResponseMessage response)
    {
        try
        {
            var content = await response.Content.ReadAsStringAsync();
            if (TryDeserialize<ErrorMessageDto>(content, out var errorContent))
            {
                return Result.Failure(
                    errorContent?.Message ?? UnknownErrorMessage,
                    response.StatusCode,
                    errorContent?.Details ?? []
                );
            }

            return Result.Failure("6.", response.StatusCode);
        }
        catch (Exception)
        {
            return Result.Failure($"7", HttpStatusCode.InternalServerError);
        }
    }

    private static bool TryDeserialize<T>(string json, out T? result)
    {
        try
        {
            result = JsonSerializer.Deserialize<T>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });
            return result != null;
        }
        catch
        {
            result = default;
            return false;
        }
    }

    public void ClearAuthorizationHeader()
    {
        _httpClient.DefaultRequestHeaders.Authorization = null;
        _isTokenSet = false; // Reseta o controle de token
    }

    public async Task<Result<TResponse>> GetAsync<TResponse>(string endpoint)
    {
        var response = await SendRequestAsync(() => _httpClient.GetAsync(endpoint));
        return await ProcessResponseAsync<TResponse>(response);
    }

    public async Task<Result> PostAsync<TRequest>(string endpoint, TRequest data)
    {
        var response = await SendRequestAsync(() => _httpClient.PostAsJsonAsync(endpoint, data));
        return response.IsSuccessStatusCode ? Result.Success() : await ProcessErrorAsync(response);
    }

    public async Task<Result<TResponse>> PostWithResponseAsync<TRequest, TResponse>(string endpoint, TRequest data)
    {
        var response = await SendRequestAsync(() => _httpClient.PostAsJsonAsync(endpoint, data));
        return await ProcessResponseAsync<TResponse>(response);
    }

    public async Task<Result> PutAsync<TRequest>(string endpoint, TRequest data)
    {
        var response = await SendRequestAsync(() => _httpClient.PutAsJsonAsync(endpoint, data));
        return response.IsSuccessStatusCode ? Result.Success() : await ProcessErrorAsync(response);
    }

    public async Task<Result> DeleteAsync(string endpoint)
    {
        var response = await SendRequestAsync(() => _httpClient.DeleteAsync(endpoint));
        return response.IsSuccessStatusCode ? Result.Success() : await ProcessErrorAsync(response);
    }

    public async Task<Result> PostMultipartAsync(string endpoint, MultipartFormDataContent content)
    {
        await SetAuthorizationHeaderAsync();

        var response = await _retryPolicy.ExecuteAsync(() => _httpClient.PostAsync(endpoint, content));

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            await HandleUnauthorizedAsync();
        }

        return response.IsSuccessStatusCode ? Result.Success() : await ProcessErrorAsync(response);
    }

    public async Task<Stream?> GetFileAsync(string endpoint)
    {
        await SetAuthorizationHeaderAsync();

        var response = await _retryPolicy.ExecuteAsync(() => _httpClient.GetAsync(endpoint));

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            await HandleUnauthorizedAsync();
        }

        return response.IsSuccessStatusCode
            ? await response.Content.ReadAsStreamAsync()
            : null;
    }

}
