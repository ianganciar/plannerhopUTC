using System.Text.Json.Serialization;

namespace PlannerParaLideres.Shared.DTOs.WebhookDtos;

public class GuruSubscriptionWebhookDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("subscription_code")]
    public string SubscriptionCode { get; set; } = string.Empty;

    [JsonPropertyName("last_status")]
    public string LastStatus { get; set; } = string.Empty;

    [JsonPropertyName("subscriber")]
    public SubscriberDto Subscriber { get; set; } = new();
}

public class SubscriberDto
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("email")]
    public string Email { get; set; } = string.Empty;

    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}
