using FluentValidation;
using Microsoft.Extensions.DependencyInjection;
using PlannerParaLideres.Application.Services.AdminServices;
using PlannerParaLideres.Application.Services.BlobStorageServices;
using PlannerParaLideres.Application.Services.DayFocusServices;
using PlannerParaLideres.Application.Services.EmailServices;
using PlannerParaLideres.Application.Services.GoogleCalendarServices;
using PlannerParaLideres.Application.Services.GuruWebhookServices;
using PlannerParaLideres.Application.Services.LeaderMonthCheckList;
using PlannerParaLideres.Application.Services.MicrosoftCalendarServices;
using PlannerParaLideres.Application.Services.MonthFocusServices;
using PlannerParaLideres.Application.Services.PlannerTaskServices;
using PlannerParaLideres.Application.Services.TeamBuildingFileServices;
using PlannerParaLideres.Application.Services.TipServices;
using PlannerParaLideres.Application.Services.UserSevices;
using PlannerParaLideres.Application.Services.YearFocusServices;
using PlannerParaLideres.Shared.Validators.UserValidators;

namespace PlannerParaLideres.Application;

public static class ApplicationModule
{
    public static IServiceCollection AddApplicationModule(this IServiceCollection services)
    {
        services
            .AddServices()
            .AddFluentValidation();

        return services;
    }

    private static IServiceCollection AddServices(this IServiceCollection services)
    {

        services.AddScoped<IUserService, UserService>();
        services.AddScoped<IPlannerTaskService, PlannerTaskService>();
        services.AddScoped<IAdminService, AdminService>();
        services.AddScoped<ILeaderMonthlyChecklistTemplateService, LeaderMonthlyChecklistTemplateService>();
        services.AddScoped<ILeaderMonthlyChecklistService, LeaderMonthlyChecklistService>();
        services.AddScoped<ITipService, TipService>();
        services.AddScoped<IMonthFocusService, MonthFocusService>();
        services.AddScoped<IYearFocusService, YearFocusService>();
        services.AddScoped<IDayFocusService, DayFocusService>();
        services.AddScoped<ITeamBuildingFileService, TeamBuildingFileService>();
        services.AddScoped<IGuruWebhookService, GuruWebhookService>();
        services.AddScoped<IEmailService, SmtpEmailService>();
        services.AddScoped<IGoogleCalendarService, GoogleCalendarService>();
        services.AddScoped<IMicrosoftCalendarService, MicrosoftCalendarService>();
        services.AddScoped<IBlobStorageService, BlobStorageService>();

        return services;
    }

    private static IServiceCollection AddFluentValidation(this IServiceCollection services)
    {
        services.AddValidatorsFromAssemblyContaining<RegisterUserInputModelValidator>();

        return services;
    }
}
