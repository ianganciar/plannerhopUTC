using PlannerParaLideres.BlazorWasm.Services.ApiServices.AdminServices;
using PlannerParaLideres.BlazorWasm.Services.ApiServices.BaseServices;
using PlannerParaLideres.BlazorWasm.Services.ApiServices.DayFocusServices;
using PlannerParaLideres.BlazorWasm.Services.ApiServices.GoogleCalendarServices;
using PlannerParaLideres.BlazorWasm.Services.ApiServices.LeaderMonthlyChecklist;
using PlannerParaLideres.BlazorWasm.Services.ApiServices.MicrosoftCalendarServices;
using PlannerParaLideres.BlazorWasm.Services.ApiServices.MonthFocusServices;
using PlannerParaLideres.BlazorWasm.Services.ApiServices.PlannerTaskServices;
using PlannerParaLideres.BlazorWasm.Services.ApiServices.TeamBuildingFileServices;
using PlannerParaLideres.BlazorWasm.Services.ApiServices.TipServices;
using PlannerParaLideres.BlazorWasm.Services.ApiServices.UserServices;
using PlannerParaLideres.BlazorWasm.Services.ApiServices.YearFocusServices;
using PlannerParaLideres.BlazorWasm.Services.AuthServices;

namespace PlannerParaLideres.BlazorWasm.Services;

public static class ServicesModule
{
    public static IServiceCollection AddServicesModule(this IServiceCollection services)
    {
        services.AddApiServices();

        return services;
    }

    public static IServiceCollection AddApiServices(this IServiceCollection services)
    {
        services.AddScoped<IBaseApiService, BaseApiService>();
        services.AddScoped<IUserApiService, UserApiService>();
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<IPlannerTaskApiService, PlannerTaskApiService>();
        services.AddScoped<IAdminApiService, AdminApiService>();
        services.AddScoped<ILeaderMonthlyChecklistTemplateApiService, LeaderMonthlyChecklistTemplateApiService>();
        services.AddScoped<ILeaderMonthlyChecklistApiService, LeaderMonthlyChecklistApiService>();
        services.AddScoped<ITipApiService, TipApiService>();
        services.AddScoped<IMonthFocusApiService, MonthFocusApiService>();
        services.AddScoped<IYearFocusApiService, YearFocusApiService>();
        services.AddScoped<IDayFocusApiService, DayFocusApiService>();
        services.AddScoped<ITeamBuildingFileApiService, TeamBuildingFileApiService>();
        services.AddScoped<IGoogleAuthApiService, GoogleAuthApiService>();
        services.AddScoped<IMicrosoftAuthApiService , MicrosoftAuthApiService>();

        return services;
    }
}
