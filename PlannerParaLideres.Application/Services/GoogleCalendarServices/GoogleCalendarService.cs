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
using PlannerParaLideres.Shared.ResultPattern;
using System.Net;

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

    private const string GOOGLE_APP_NAME = "OAuth Protagonize";

    public async Task<Result> SyncEventsFromGoogleCalendarAsync(AppUser user)
    {
        try
        {
            var credentials = await _unitOfWork.GoogleCalendarCredentialRepository.GetByUserIdAsync(user.Id);
            if (credentials == null)
                return Result.Failure("Credenciais do Google não encontradas.");

            if (credentials.Expiration <= DateTime.UtcNow)
            {
                var refreshResult = await RefreshAccessToken(credentials);
                if (!refreshResult)
                    return Result.Failure("Falha ao atualizar token de acesso.");
            }

            var service = new CalendarService(new BaseClientService.Initializer
            {
                HttpClientInitializer = GoogleCredential.FromAccessToken(credentials.AccessToken),
                ApplicationName = GOOGLE_APP_NAME
            });

            // 🔄 Usa syncToken se existir
            EventsResource.ListRequest request;

            if (!string.IsNullOrWhiteSpace(credentials.SyncToken))
            {
                request = service.Events.List("primary");
                request.SyncToken = credentials.SyncToken;
            }
            else
            {
                request = service.Events.List("primary");
                request.ShowDeleted = true;
                request.SingleEvents = true;
            }

            var events = await request.ExecuteAsync();

            if (events.Items == null || events.Items.Count == 0)
                return Result.Success("Nenhum evento novo encontrado.");

            var cutoffDate = DateTime.UtcNow.AddMonths(-6); // ⛔ não criar eventos mais antigos que isso

            foreach (var ev in events.Items)
            {
                if (string.IsNullOrWhiteSpace(ev.Id))
                    continue;

                var existingTask = await _unitOfWork.PlannerTaskRepository.GetByGoogleEventIdAsync(ev.Id, user.Id);

                if (ev.Status == "cancelled")
                {
                    if (existingTask != null)
                    {
                        existingTask.Delete(); // marca como excluído
                        await _unitOfWork.PlannerTaskRepository.UpdateAsync(existingTask);
                    }

                    continue;
                }

                var startDateTime = ev.Start?.DateTime ?? ParseDateOnly(ev.Start?.Date);
                var endDateTime = ev.End?.DateTime ?? ParseDateOnly(ev.End?.Date);
                if (startDateTime == null || endDateTime == null)
                    continue;

                var allDay = ev.Start?.DateTime == null && ev.Start?.Date != null;
                if (allDay)
                    endDateTime = endDateTime.Value.AddDays(-1); // fim exclusivo

                if (existingTask == null)
                {
                    // 🔍 ignora evento antigo
                    if (startDateTime.Value < cutoffDate)
                        continue;

                    // Para novos eventos do Google Calendar, usar timezone padrão ou detectar do evento
                    var userTimeZone = "America/Sao_Paulo"; // Timezone padrão

                    // Tentar extrair timezone do evento se disponível
                    if (!string.IsNullOrWhiteSpace(ev.Start?.TimeZone))
                    {
                        try
                        {
                            TimeZoneInfo.FindSystemTimeZoneById(ev.Start.TimeZone);
                            userTimeZone = ev.Start.TimeZone;
                        }
                        catch
                        {
                            // Manter timezone padrão se inválido
                        }
                    }

                    var newTask = new PlannerTask(
                        title: ev.Summary ?? "(Sem título)",
                        description: ev.Description ?? string.Empty,
                        color: "#673AB7",
                        isCompleted: false,
                        priority: Domain.Entities.Tasks.PriorityLevel.Nenhuma,
                        taskType: Domain.Entities.Tasks.TaskTypeEnum.PlannerTask,
                        startDateLocal: startDateTime.Value.Date,
                        endDateLocal: endDateTime.Value.Date,
                        startTimeLocal: allDay ? TimeSpan.Zero : startDateTime.Value.TimeOfDay,
                        endTimeLocal: allDay ? TimeSpan.Zero : endDateTime.Value.TimeOfDay,
                        allDay: allDay,
                        userId: user.Id,
                        userTimeZone: userTimeZone,
                        monthFocusId: null,
                        yearFocusId: null,
                        leaderMonthlyChecklistItemId: null
                    );

                    newTask.SetGoogleTaskId(ev.Id);
                    await _unitOfWork.PlannerTaskRepository.AddAsync(newTask);
                }
                else
                {
                    // Verificar se houve mudanças
                    var hasChanges =
                        existingTask.Title != ev.Summary ||
                        existingTask.Description != ev.Description ||
                        existingTask.GetStartDateLocal(existingTask.UserTimeZone) != startDateTime.Value.Date ||
                        existingTask.GetEndDateLocal(existingTask.UserTimeZone) != endDateTime.Value.Date ||
                        existingTask.AllDay != allDay;

                    if (!allDay)
                    {
                        hasChanges = hasChanges ||
                            existingTask.GetStartTimeLocal(existingTask.UserTimeZone) != startDateTime.Value.TimeOfDay ||
                            existingTask.GetEndTimeLocal(existingTask.UserTimeZone) != endDateTime.Value.TimeOfDay;
                    }

                    if (hasChanges)
                    {
                        existingTask.UpdateDetails(
                            ev.Summary ?? "(Sem título)",
                            ev.Description ?? string.Empty,
                            existingTask.Color,
                            existingTask.Priority,
                            existingTask.TaskType);

                        existingTask.SetDatesAndTimes(
                            startDateTime.Value.Date,
                            endDateTime.Value.Date,
                            allDay ? TimeSpan.Zero : startDateTime.Value.TimeOfDay,
                            allDay ? TimeSpan.Zero : endDateTime.Value.TimeOfDay,
                            allDay,
                            existingTask.UserTimeZone
                        );

                        await _unitOfWork.PlannerTaskRepository.UpdateAsync(existingTask);
                    }
                }
            }

            // ✅ Salva novo syncToken se existir
            if (!string.IsNullOrWhiteSpace(events.NextSyncToken))
            {
                credentials.SyncToken = events.NextSyncToken;
                await _unitOfWork.GoogleCalendarCredentialRepository.AddOrUpdateAsync(credentials);
            }

            await _unitOfWork.SaveChangesAsync();
            return Result.Success("Sincronização concluída com sucesso.");
        }
        catch (Google.GoogleApiException ex) when (ex.HttpStatusCode == HttpStatusCode.Gone)
        {
            var credentials = await _unitOfWork.GoogleCalendarCredentialRepository.GetByUserIdAsync(user.Id);
            if (credentials != null)
            {
                credentials.SyncToken = null;
                await _unitOfWork.GoogleCalendarCredentialRepository.AddOrUpdateAsync(credentials);
                await _unitOfWork.SaveChangesAsync();
            }

            return Result.Failure("SyncToken expirado. Uma nova sincronização completa será feita.");
        }
        catch (Exception ex)
        {
            return Result.Failure($"Erro ao sincronizar com o Google Calendar: {ex.Message}");
        }
    }

    private static DateTime? ParseDateOnly(string? date)
    {
        if (string.IsNullOrWhiteSpace(date))
            return null;

        if (DateTime.TryParse(date, out var result))
            return result;

        return null;
    }

    public async Task CreateGoogleEventAsync(PlannerTask task, AppUser user)
    {
        try
        {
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

            var newEvent = new Event
            {
                Summary = task.Title,
                Description = task.Description
            };

            if (task.AllDay)
            {
                // Para eventos all-day, usar apenas a data (sem horário)
                var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(task.UserTimeZone);
                var startLocal = TimeZoneInfo.ConvertTimeFromUtc(task.StartDateTimeUtc, timeZoneInfo);
                var endLocal = TimeZoneInfo.ConvertTimeFromUtc(task.EndDateTimeUtc, timeZoneInfo);

                newEvent.Start = new EventDateTime
                {
                    Date = startLocal.ToString("yyyy-MM-dd"),
                    TimeZone = task.UserTimeZone
                };
                newEvent.End = new EventDateTime
                {
                    Date = endLocal.AddDays(1).ToString("yyyy-MM-dd"), // Google espera dia seguinte para all-day
                    TimeZone = task.UserTimeZone
                };
            }
            else
            {
                // Para eventos com horário específico, usar UTC
                newEvent.Start = new EventDateTime
                {
                    DateTimeDateTimeOffset = new DateTimeOffset(task.StartDateTimeUtc, TimeSpan.Zero)
                };
                newEvent.End = new EventDateTime
                {
                    DateTimeDateTimeOffset = new DateTimeOffset(task.EndDateTimeUtc, TimeSpan.Zero)
                };
            }

            if (!string.IsNullOrWhiteSpace(task.Location))
            {
                newEvent.Location = task.Location;
            }

            var createdEvent = await service.Events.Insert(newEvent, "primary").ExecuteAsync();

            task.SetGoogleTaskId(createdEvent.Id);
            await _unitOfWork.PlannerTaskRepository.UpdateAsync(task);
            await _unitOfWork.SaveChangesAsync();
        }
        catch (Exception)
        {
            // Log error but don't throw
        }
    }

    public async Task UpdateGoogleEventAsync(PlannerTask task, AppUser user)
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

            var existingEvent = await service.Events.Get("primary", task.GoogletaskId).ExecuteAsync();
            if (existingEvent == null)
                return;

            existingEvent.Summary = task.Title;
            existingEvent.Description = task.Description;

            // Tratamento correto de timezone conforme o método Create
            if (task.AllDay)
            {
                // Para eventos all-day, usar apenas a data (sem horário)
                var timeZoneInfo = TimeZoneInfo.FindSystemTimeZoneById(task.UserTimeZone);
                var startLocal = TimeZoneInfo.ConvertTimeFromUtc(task.StartDateTimeUtc, timeZoneInfo);
                var endLocal = TimeZoneInfo.ConvertTimeFromUtc(task.EndDateTimeUtc, timeZoneInfo);

                existingEvent.Start = new EventDateTime
                {
                    Date = startLocal.ToString("yyyy-MM-dd"),
                    TimeZone = task.UserTimeZone
                };
                existingEvent.End = new EventDateTime
                {
                    Date = endLocal.AddDays(1).ToString("yyyy-MM-dd"), // Google espera dia seguinte para all-day
                    TimeZone = task.UserTimeZone
                };
            }
            else
            {
                // Para eventos com horário específico, usar UTC
                existingEvent.Start = new EventDateTime
                {
                    DateTimeDateTimeOffset = new DateTimeOffset(task.StartDateTimeUtc, TimeSpan.Zero)
                };
                existingEvent.End = new EventDateTime
                {
                    DateTimeDateTimeOffset = new DateTimeOffset(task.EndDateTimeUtc, TimeSpan.Zero)
                };
            }

            if (!string.IsNullOrWhiteSpace(task.Location))
            {
                existingEvent.Location = task.Location;
            }

            await service.Events.Update(existingEvent, "primary", task.GoogletaskId).ExecuteAsync();
        }
        catch (Exception)
        {
            // Log error but don't throw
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

            // Limpar o ID do Google após deletar com sucesso
            task.SetGoogleTaskId(string.Empty);
            await _unitOfWork.PlannerTaskRepository.UpdateAsync(task);
            await _unitOfWork.SaveChangesAsync();
        }
        catch (Exception)
        {
            // Log error but don't throw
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