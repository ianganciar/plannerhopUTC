using Blazored.LocalStorage;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MudBlazor;
using MudBlazor.Services;
using PlannerParaLideres.BlazorWasm.Services;
using PlannerParaLideres.BlazorWasm.Services.AuthServices.AuthStateProviders;
using PlannerParaLideres.BlazorWasm.Services.RefreshServices;
using Radzen;
using System.Net.Http.Json;

namespace PlannerParaLideres.BlazorWasm;
public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebAssemblyHostBuilder.CreateDefault(args);
        builder.RootComponents.Add<App>("#app");
        builder.RootComponents.Add<HeadOutlet>("head::after");

        builder.Services.AddSingleton<RefreshService>();

        // Add Radzen
        builder.Services.AddRadzenComponents();

        //Add MudBlazor
        builder.Services.AddMudServices(config =>
        {
            config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomCenter;
            config.SnackbarConfiguration.VisibleStateDuration = 5000;
            config.SnackbarConfiguration.ClearAfterNavigation = true;
        });

        //Config appsettings.json
        var httpClient = new HttpClient { BaseAddress = new Uri(builder.HostEnvironment.BaseAddress) };
        var appSettings = await httpClient.GetFromJsonAsync<AppSettings>("appsettings.json") ?? throw new InvalidOperationException("appsettings is not configured.");
        var baseUrl = appSettings.BaseUrls.ApiPlannerForLeaders;

        // Add HttpClient with BaseUrl
        builder.Services.AddScoped(sp => new HttpClient { BaseAddress = new Uri(baseUrl) });

        // Add Services
        builder.Services.AddServicesModule();

        // Add Auth
        builder.Services.AddBlazoredLocalStorage();
        builder.Services.AddCascadingAuthenticationState();
        builder.Services.AddAuthorizationCore();
        builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();

        await builder.Build().RunAsync();
    }

    // appsettings classes
    public class AppSettings
    {
        public BaseUrls BaseUrls { get; set; } = new BaseUrls();
    }

    public class BaseUrls
    {
        public string ApiPlannerForLeaders { get; set; } = string.Empty;
    }
}
