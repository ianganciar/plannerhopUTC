using Azure.Core;
using Microsoft.Extensions.Configuration;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Kiota.Abstractions;
using Microsoft.Kiota.Abstractions.Authentication;
using PlannerParaLideres.Domain.Entities;
using PlannerParaLideres.Domain.Entities.Microsoft;
using PlannerParaLideres.Domain.Entities.Tasks;
using PlannerParaLideres.Infrastructure.Persistence.UnitOfWork;
using PlannerParaLideres.Shared.ResultPattern;
using System.Text.Json;

namespace PlannerParaLideres.Application.Services.MicrosoftCalendarServices;

public class MicrosoftCalendarService : IMicrosoftCalendarService
{
    private readonly IConfiguration _config;
    private readonly IUnitOfWork _unitOfWork;

    public MicrosoftCalendarService(IConfiguration config, IUnitOfWork unitOfWork)
    {
        _config = config;
        _unitOfWork = unitOfWork;
    }

    public async Task<Result> SyncEventsFromMicrosoftCalendarAsync(AppUser user)
    {
        try
        {
            var credentials = await _unitOfWork.MicrosoftCalendarCredentialRepository.GetByUserIdAsync(user.Id);
            if (credentials == null)
                return Result.Failure("Credenciais do Microsoft Calendar não encontradas.");

            if (credentials.Expiration <= DateTime.UtcNow)
            {
                var refreshed = await RefreshAccessToken(credentials);
                if (!refreshed)
                    return Result.Failure("Token expirado e falha ao atualizar.");
            }

            var graphClient = GetGraphClient(credentials.AccessToken);

            // Define o intervalo de 6 meses
            var startDateTime = DateTime.UtcNow.AddMonths(-6).ToString("o");
            var endDateTime = DateTime.UtcNow.AddMonths(+6).ToString("o");

            // Monta URL para buscar eventos do intervalo
            var requestUrl = $"https://graph.microsoft.com/v1.0/me/calendarView?startDateTime={startDateTime}&endDateTime={endDateTime}&$select=id,subject,start,end,isCancelled,body";

            var requestInfo = new RequestInformation
            {
                HttpMethod = Method.GET,
                URI = new Uri(requestUrl)
            };

            var page = await graphClient.RequestAdapter.SendAsync<Microsoft.Graph.Models.EventCollectionResponse>(
                requestInfo,
                Microsoft.Graph.Models.EventCollectionResponse.CreateFromDiscriminatorValue,
                default
            );

            if (page?.Value is null)
                return Result.Success("Nenhum evento encontrado.");

            foreach (var ev in page.Value)
            {
                if (ev.Id is null || ev.Start?.DateTime is null)
                    continue;

                var start = DateTime.Parse(ev.Start.DateTime);
                var end = ev.End?.DateTime != null ? DateTime.Parse(ev.End.DateTime) : start;

                var existing = await _unitOfWork.PlannerTaskRepository.GetByMicrosoftEventIdAsync(ev.Id, user.Id);

                if (ev.IsCancelled == true)
                {
                    if (existing != null)
                    {
                        existing.Delete();
                        await _unitOfWork.PlannerTaskRepository.UpdateAsync(existing);
                    }
                    continue;
                }

                var title = ev.Subject ?? existing?.Title ?? "Sem título";
                var description = ev.Body?.Content ?? existing?.Description ?? "";

                if (existing == null)
                {
                    var newTask = new Domain.Entities.Tasks.PlannerTask(
                        title: title,
                        description: description,
                        color: "#3f51b5",
                        isCompleted: false,
                        priority: Domain.Entities.Tasks.PriorityLevel.Nenhuma,
                        taskType: Domain.Entities.Tasks.TaskTypeEnum.PlannerTask,
                        startDate: start.Date,
                        endDate: end.Date,
                        startTime: start.TimeOfDay,
                        endTime: end.TimeOfDay,
                        allDay: false,
                        userId: user.Id,
                        monthFocusId: null,
                        yearFocusId: null,
                        leaderMonthlyChecklistItemId: null
                    );

                    newTask.SetMicrosoftTaskId(ev.Id);
                    await _unitOfWork.PlannerTaskRepository.AddAsync(newTask);
                }
                else
                {
                    existing.UpdateDetails(title, description, existing.Color, existing.Priority, existing.TaskType);
                    existing.SetDatesAndTimes(start.Date, end.Date, start.TimeOfDay, end.TimeOfDay, false);
                    await _unitOfWork.PlannerTaskRepository.UpdateAsync(existing);
                }
            }

            await _unitOfWork.SaveChangesAsync();
            return Result.Success("Sincronização completa com Microsoft Calendar.");
        }
        catch (Exception ex)
        {
            return Result.Failure("Erro na sincronização do Microsoft Calendar: " + ex.Message);
        }
    }




    public async Task CreateMicrosoftEventAsync(Domain.Entities.Tasks.PlannerTask task, AppUser user)
    {
        try
        {

            var credentials = await _unitOfWork.MicrosoftCalendarCredentialRepository.GetByUserIdAsync(user.Id);
            if (credentials == null) return;

            if (credentials.Expiration <= DateTime.UtcNow)
            {
                var refreshed = await RefreshAccessToken(credentials);
                if (!refreshed) return;
            }

            var graphClient = GetGraphClient(credentials.AccessToken);

            var @event = new Event
            {
                Subject = task.Title,
                Body = new ItemBody
                {
                    Content = task.Description,
                    ContentType = BodyType.Text
                },
                Start = new DateTimeTimeZone
                {
                    DateTime = task.StartDateTime.ToString("o"),
                    TimeZone = "America/Sao_Paulo"
                },
                End = new DateTimeTimeZone
                {
                    DateTime = task.EndDateTime.ToString("o"),
                    TimeZone = "America/Sao_Paulo"
                },
                Location = new Location
                {
                    DisplayName = task.Location
                }
            };

            var created = await graphClient.Me.Events.PostAsync(@event);
            if (created?.Id is null) return;

            task.SetMicrosoftTaskId(created.Id);
            await _unitOfWork.PlannerTaskRepository.UpdateAsync(task);
            await _unitOfWork.SaveChangesAsync();

        }
        catch (Exception) { }
    }

    public async Task UpdateMicrosoftEventAsync(Domain.Entities.Tasks.PlannerTask task, AppUser user)
    {
        try
        {

            if (string.IsNullOrWhiteSpace(task.MicrosofttaskId))
                return;

            var credentials = await _unitOfWork.MicrosoftCalendarCredentialRepository.GetByUserIdAsync(user.Id);
            if (credentials == null) return;

            if (credentials.Expiration <= DateTime.UtcNow)
            {
                var refreshed = await RefreshAccessToken(credentials);
                if (!refreshed) return;
            }

            var graphClient = GetGraphClient(credentials.AccessToken);

            var updatedEvent = new Event
            {
                Subject = task.Title,
                Body = new ItemBody
                {
                    Content = task.Description,
                    ContentType = BodyType.Text
                },
                Start = new DateTimeTimeZone
                {
                    DateTime = task.StartDateTime.ToString("o"),
                    TimeZone = "America/Sao_Paulo"
                },
                End = new DateTimeTimeZone
                {
                    DateTime = task.EndDateTime.ToString("o"),
                    TimeZone = "America/Sao_Paulo"
                },
                Location = new Location
                {
                    DisplayName = task.Location
                }
            };

            await graphClient.Me.Events[task.MicrosofttaskId].PatchAsync(updatedEvent);
        }
        catch (Exception) { }
    }

    public async Task DeleteMicrosoftEventAsync(Domain.Entities.Tasks.PlannerTask task, AppUser user)
    {
        try
        {

            if (string.IsNullOrWhiteSpace(task.MicrosofttaskId))
                return;

            var credentials = await _unitOfWork.MicrosoftCalendarCredentialRepository.GetByUserIdAsync(user.Id);
            if (credentials == null) return;

            if (credentials.Expiration <= DateTime.UtcNow)
            {
                var refreshed = await RefreshAccessToken(credentials);
                if (!refreshed) return;
            }

            var graphClient = GetGraphClient(credentials.AccessToken);
            await graphClient.Me.Events[task.MicrosofttaskId].DeleteAsync();

            task.SetMicrosoftTaskId(string.Empty);
            await _unitOfWork.PlannerTaskRepository.UpdateAsync(task);
            await _unitOfWork.SaveChangesAsync();
        }
        catch (Exception) { }
    }
    private GraphServiceClient GetGraphClient(string accessToken)
    {
        var tokenProvider = new SimpleAccessTokenProvider(accessToken);
        var authProvider = new BaseBearerTokenAuthenticationProvider(tokenProvider);
        var httpClient = GraphClientFactory.Create(authProvider);
        return new GraphServiceClient(httpClient);
    }

    private async Task<bool> RefreshAccessToken(MicrosoftCalendarCredential credential)
    {
        var clientId = _config["Microsoft:ClientId"];
        var clientSecret = _config["Microsoft:ClientSecret"];
        var tenantId = _config["Microsoft:TenantId"];
        var redirectUri = _config["Microsoft:RedirectUri"];

        var httpClient = new HttpClient();
        var tokenEndpoint = $"https://login.microsoftonline.com/{tenantId}/oauth2/v2.0/token";

        var content = new FormUrlEncodedContent(new[]
        {
        new KeyValuePair<string, string>("client_id", clientId),
        new KeyValuePair<string, string>("client_secret", clientSecret),
        new KeyValuePair<string, string>("grant_type", "refresh_token"),
        new KeyValuePair<string, string>("refresh_token", credential.RefreshToken),
        new KeyValuePair<string, string>("redirect_uri", redirectUri),
        new KeyValuePair<string, string>("scope", "https://graph.microsoft.com/.default offline_access")
    });

        var response = await httpClient.PostAsync(tokenEndpoint, content);
        var json = await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
            return false;

        var tokenData = JsonSerializer.Deserialize<JsonElement>(json);

        credential.AccessToken = tokenData.GetProperty("access_token").GetString()!;
        credential.RefreshToken = tokenData.GetProperty("refresh_token").GetString()!;
        credential.Expiration = DateTime.UtcNow.AddSeconds(tokenData.GetProperty("expires_in").GetInt32());

        await _unitOfWork.MicrosoftCalendarCredentialRepository.AddOrUpdateAsync(credential);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

}

public class CustomTokenProvider : TokenCredential
{
    private readonly AccessToken _accessToken;

    public CustomTokenProvider(AccessToken accessToken)
    {
        _accessToken = accessToken;
    }

    public override AccessToken GetToken(TokenRequestContext requestContext, CancellationToken cancellationToken)
    {
        return _accessToken;
    }

    public override ValueTask<AccessToken> GetTokenAsync(TokenRequestContext requestContext, CancellationToken cancellationToken)
    {
        return new ValueTask<AccessToken>(_accessToken);
    }
}


public class SimpleAccessTokenProvider : IAccessTokenProvider
{
    private readonly string _accessToken;

    public SimpleAccessTokenProvider(string accessToken)
    {
        _accessToken = accessToken;
    }

    public Task<string> GetAuthorizationTokenAsync(Uri uri, Dictionary<string, object>? additionalAuthenticationContext = null, CancellationToken cancellationToken = default)
    {
        return Task.FromResult(_accessToken);
    }

    public AllowedHostsValidator AllowedHostsValidator => new();
}
