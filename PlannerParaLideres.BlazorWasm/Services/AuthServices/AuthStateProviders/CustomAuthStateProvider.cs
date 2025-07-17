using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using PlannerParaLideres.BlazorWasm.Services.ApiServices.BaseServices;
using System.IdentityModel.Tokens.Jwt;
using System.Net.Http;
using System.Security.Claims;

namespace PlannerParaLideres.BlazorWasm.Services.AuthServices.AuthStateProviders;

public class CustomAuthStateProvider : AuthenticationStateProvider
{

    private readonly ILocalStorageService _localStorage;
    private readonly IBaseApiService _apiService;

    public CustomAuthStateProvider(ILocalStorageService localStorage, IBaseApiService apiService)
    {
        _localStorage = localStorage;
        _apiService = apiService;
    }

    public async override Task<AuthenticationState> GetAuthenticationStateAsync()
    {
        var token = await _localStorage.GetItemAsync<string>("authToken");

        if (string.IsNullOrEmpty(token))
        {
            return new AuthenticationState(new ClaimsPrincipal(new ClaimsIdentity()));
        }

        var identity = GetClaimsIdentity(token);
        var user = new ClaimsPrincipal(identity);
        return new AuthenticationState(user);
    }

    public async Task MarkUserAsAuthenticated(string token)
    {
        await _localStorage.SetItemAsync("authToken", token);
        var identity = GetClaimsIdentity(token);
        var user = new ClaimsPrincipal(identity);

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
    }

    public async Task MarkUserAsLoggedOut()
    {
        await _localStorage.RemoveItemAsync("authToken");

        // Removendo o token do HttpClient
        _apiService.ClearAuthorizationHeader();

        var anonymousUser = new ClaimsPrincipal(new ClaimsIdentity());

        NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(anonymousUser)));
    }

    private static ClaimsIdentity GetClaimsIdentity(string token)
    {
        try
        {
            var handler = new JwtSecurityTokenHandler();
            var jwtToken = handler.ReadJwtToken(token);

            if (jwtToken == null)
                return new ClaimsIdentity();

            var claims = jwtToken.Claims.ToList();

            
            var roleClaims = claims.Where(c => c.Type == ClaimTypes.Role).Select(c => c.Value).ToList();
            foreach (var role in roleClaims)
            {
                claims.Add(new Claim(ClaimTypes.Role, role)); 
            }

            return new ClaimsIdentity(claims, "jwt");
        }
        catch (Exception)
        {
            return new ClaimsIdentity();
        }
    }

}
