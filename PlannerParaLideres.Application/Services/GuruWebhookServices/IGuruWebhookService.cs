using PlannerParaLideres.Shared.DTOs.WebhookDtos;
using PlannerParaLideres.Shared.ResultPattern;

namespace PlannerParaLideres.Application.Services.GuruWebhookServices;
public interface IGuruWebhookService
{
    Task<Result> ProcessSubscriptionAsync(GuruSubscriptionWebhookDto dto);
}