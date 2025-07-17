using Microsoft.AspNetCore.Components.Authorization;
using PlannerParaLideres.BlazorWasm.Services.AuthServices.AuthStateProviders;

namespace PlannerParaLideres.BlazorWasm.Services.AuthServices;

public class AuthService : IAuthService
{

    private readonly AuthenticationStateProvider _authStateProvider;

    public AuthService(AuthenticationStateProvider authStateProvider)
    {
        _authStateProvider = authStateProvider;
    }

    public async Task MarkUserAsAuthenticated(string token)
    {
        var customAuthStateProvider = (CustomAuthStateProvider)_authStateProvider;
        await customAuthStateProvider.MarkUserAsAuthenticated(token);
    }

    public async Task MarkUserAsLoggedOut()
    {
        var customAuthStateProvider = (CustomAuthStateProvider)_authStateProvider;
        await customAuthStateProvider.MarkUserAsLoggedOut();
    }
}


