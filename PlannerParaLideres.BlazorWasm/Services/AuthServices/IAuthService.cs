namespace PlannerParaLideres.BlazorWasm.Services.AuthServices;

public interface IAuthService
{
    Task MarkUserAsAuthenticated(string token);
    Task MarkUserAsLoggedOut();
}
