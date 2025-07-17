using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using PlannerParaLideres.Domain.Entities.Google;
using PlannerParaLideres.Domain.Entities.Tasks;
using PlannerParaLideres.Domain.Entities;
using PlannerParaLideres.Infrastructure.Persistence.UnitOfWork;
using System.Text.Json;
using Google.Apis.Calendar.v3;
using Google.Apis.Services;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3.Data;

namespace PlannerParaLideres.Application.Services.GoogleCalendarServices;
public class GoogleCalendarService : IGoogleCalendarService
{
    private readonly IConfiguration _config;
    private readonly IUnitOfWork _unitOfWork;

    public GoogleCalendarService(IConfiguration config, IUnitOfWork unitOfWork)
    {
        _config = config;
        _unitOfWork = unitOfWork;
    }
    private const string GOOGLE_APP_NAME = "PlannerParaLideres";

    public async Task CreateGoogleEventAsync(PlannerTask task, AppUser user)
    {
        try { 

        var credentials = await _unitOfWork.GoogleCalendarCredentialRepository.GetByUserIdAsync(user.Id);
        if (credentials == null)
            return;

        if (credentials.Expiration <= DateTime.UtcNow)
        {
            var refreshResult = await RefreshAccessToken(credentials);
            if (!refreshResult)
                return;
        }

        var service = new CalendarService(new BaseClientService.Initializer
        {
            HttpClientInitializer = GoogleCredential.FromAccessToken(credentials.AccessToken),
            ApplicationName = GOOGLE_APP_NAME
        });

            var saoPauloOffset = TimeSpan.FromHours(-3);

            var newEvent = new Event
            {
                Summary = task.Title,
                Description = task.Description,
                Start = new EventDateTime
                {
                    DateTimeDateTimeOffset = new DateTimeOffset(task.StartDateTime, saoPauloOffset)
                    // NÃO usar .DateTime nem .TimeZone
                },
                End = new EventDateTime
                {
                    DateTimeDateTimeOffset = new DateTimeOffset(task.EndDateTime, saoPauloOffset)
                },
                Location = string.IsNullOrWhiteSpace(task.Location) ? null : task.Location
            };

            var createdEvent = await service.Events.Insert(newEvent, "primary").ExecuteAsync();

        task.SetGoogleTaskId(createdEvent.Id);
        await _unitOfWork.PlannerTaskRepository.UpdateAsync(task);
        await _unitOfWork.SaveChangesAsync();

             }
        catch (Exception)
        {
        }
    }

    public async Task UpdateGoogleEventAsync(PlannerTask task, AppUser user)
    {
        try { 
        if (string.IsNullOrWhiteSpace(task.GoogletaskId))
            return;

        var credentials = await _unitOfWork.GoogleCalendarCredentialRepository.GetByUserIdAsync(user.Id);
        if (credentials == null)
            return;

        if (credentials.Expiration <= DateTime.UtcNow)
        {
            var refreshResult = await RefreshAccessToken(credentials);
            if (!refreshResult)
                return;
        }

        var service = new CalendarService(new BaseClientService.Initializer
        {
            HttpClientInitializer = GoogleCredential.FromAccessToken(credentials.AccessToken),
            ApplicationName = GOOGLE_APP_NAME
        });

        var existingEvent = await service.Events.Get("primary", task.GoogletaskId).ExecuteAsync();
        if (existingEvent == null)
            return;

        existingEvent.Summary = task.Title;
        existingEvent.Description = task.Description;
        existingEvent.Start = new EventDateTime { DateTime = task.StartDateTime};
        existingEvent.End = new EventDateTime { DateTime = task.EndDateTime};
        existingEvent.Location = task.Location;

        await service.Events.Update(existingEvent, "primary", task.GoogletaskId).ExecuteAsync();

        }
        catch (Exception)
        {
        }
    }

    public async Task DeleteGoogleEventAsync(PlannerTask task, AppUser user)
    {
        try
        {

            if (string.IsNullOrWhiteSpace(task.GoogletaskId))
                return;

            var credentials = await _unitOfWork.GoogleCalendarCredentialRepository.GetByUserIdAsync(user.Id);
            if (credentials == null)
                return;

            if (credentials.Expiration <= DateTime.UtcNow)
            {
                var refreshResult = await RefreshAccessToken(credentials);
                if (!refreshResult)
                    return;
            }

            var service = new CalendarService(new BaseClientService.Initializer
            {
                HttpClientInitializer = GoogleCredential.FromAccessToken(credentials.AccessToken),
                ApplicationName = GOOGLE_APP_NAME
            });

            await service.Events.Delete("primary", task.GoogletaskId).ExecuteAsync();

            task.SetGoogleTaskId(string.Empty);
            await _unitOfWork.PlannerTaskRepository.UpdateAsync(task);
            await _unitOfWork.SaveChangesAsync();
        }
        catch (Exception)
        {
        }
    }


    private async Task<bool> RefreshAccessToken(GoogleCalendarCredential credential)
    {
        var clientId = _config["Google:ClientId"];
        var clientSecret = _config["Google:ClientSecret"];

        var request = new HttpRequestMessage(HttpMethod.Post, "https://oauth2.googleapis.com/token")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                {"client_id", clientId},
                {"client_secret", clientSecret},
                {"refresh_token", credential.RefreshToken},
                {"grant_type", "refresh_token"}
            })
        };

        var httpClient = new HttpClient();

        var response = await httpClient.SendAsync(request);
        var json = await response.Content.ReadAsStringAsync();

        var data = JsonSerializer.Deserialize<JsonElement>(json);
        if (!data.TryGetProperty("access_token", out var accessToken))
            return false;

        credential.AccessToken = accessToken.GetString()!;
        credential.Expiration = DateTime.UtcNow.AddSeconds(data.GetProperty("expires_in").GetInt32());
        await _unitOfWork.GoogleCalendarCredentialRepository.AddOrUpdateAsync(credential);
        await _unitOfWork.SaveChangesAsync();
        return true;
    }

}
