using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using PlannerParaLideres.Domain.Repositories;
using PlannerParaLideres.Infrastructure.Auth;
using PlannerParaLideres.Infrastructure.Persistence.Data;
using PlannerParaLideres.Infrastructure.Persistence.UnitOfWork;
using PlannerParaLideres.Infrastructure.Repositories;

namespace PlannerParaLideres.Infrastructure;
public static class InfrastructureModule
{
    public static IServiceCollection AddInfrastructureModule(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContext(configuration)
            .AddJwtTokenGenerator()
            .AddRepositories()
            .AddUnitOfWork();

        return services;
    }

    private static IServiceCollection AddDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

        services.AddDbContext<AppDbContext>(options =>
            options.UseSqlServer(connectionString, sqlOptions => sqlOptions.EnableRetryOnFailure(
            maxRetryCount: 5, // Número de tentativas antes de falhar
            maxRetryDelay: TimeSpan.FromSeconds(10), // Tempo máximo entre tentativas
            errorNumbersToAdd: null) // Deixe como null para habilitar para todos os erros transitórios
    ));

        return services;
    }

    private static IServiceCollection AddJwtTokenGenerator(this IServiceCollection services)
    {

        services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();

        return services;
    }

    private static IServiceCollection AddRepositories(this IServiceCollection services)
    {

        services.AddScoped<IPlannerTaskRepository, PlannerTaskRepository>();
        services.AddScoped<ILeaderMonthlyChecklistTemplateRepository, LeaderMonthlyChecklistTemplateRepository>();
        services.AddScoped<ILeaderMonthlyChecklistItemRepository, LeaderMonthlyChecklistItemRepository>();
        services.AddScoped<ITipRepository, TipRepository>();
        services.AddScoped<IMonthFocusRepository,MonthFocusRepository>();
        services.AddScoped<IYearFocusRepository,YearFocusRepository>();
        services.AddScoped<IDayFocusRepository,DayFocusRepository>();
        services.AddScoped<ITeamBuildingFileRepository,TeamBuildingFileRepository>();
        services.AddScoped<IGoogleCalendarCredentialRepository, GoogleCalendarCredentialRepository>();
        services.AddScoped<IMicrosoftCalendarCredentialRepository, MicrosoftCalendarCredentialRepository>();

        return services;
    }

    private static IServiceCollection AddUnitOfWork(this IServiceCollection services)
    {

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }


}
