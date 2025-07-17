using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PlannerParaLideres.Domain.Entities.Microsoft;
using PlannerParaLideres.Domain.Entities;
using PlannerParaLideres.Infrastructure.Persistence.UnitOfWork;
using PlannerParaLideres.Shared.DTOs.MicrosoftCalendarDtos;
using System.Net.Http.Headers;
using System.Security.Claims;
using System.Text.Json;

namespace PlannerParaLideres.API.Controllers;

[Route("api/microsoft-auth")]
[ApiController]
public class MicrosoftAuthController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly UserManager<AppUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;

    public MicrosoftAuthController(IConfiguration config, UserManager<AppUser> userManager, IUnitOfWork unitOfWork)
    {
        _config = config;
        _userManager = userManager;
        _unitOfWork = unitOfWork;
    }

    [HttpGet("connect")]
    [Authorize]
    public async Task<IActionResult> Connect()
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail))
            return Unauthorized();

        var user = await _userManager.FindByEmailAsync(userEmail);
        if (user is null)
            return Unauthorized();

        var clientId = _config["Microsoft:ClientId"];
        var tenantId = _config["Microsoft:TenantId"];
        var redirectUri = _config["Microsoft:RedirectUri"];
        var scope = "offline_access Calendars.ReadWrite User.Read";

        var url = $"https://login.microsoftonline.com/{tenantId}/oauth2/v2.0/authorize" +
                  $"?client_id={clientId}" +
                  $"&response_type=code" +
                  $"&redirect_uri={Uri.EscapeDataString(redirectUri)}" +
                  $"&response_mode=query" +
                  $"&scope={Uri.EscapeDataString(scope)}" +
                  $"&state={user.Id}";

        return Ok(new MicrosoftAuthUrlDto { Url = url });
    }

    [HttpGet("callback")]
    public async Task<IActionResult> Callback([FromQuery] string code, [FromQuery] string state)
    {
        var clientId = _config["Microsoft:ClientId"];
        var clientSecret = _config["Microsoft:ClientSecret"];
        var redirectUri = _config["Microsoft:RedirectUri"];
        var tenantId = _config["Microsoft:TenantId"];

        var tokenRequest = new HttpRequestMessage(HttpMethod.Post, $"https://login.microsoftonline.com/{tenantId}/oauth2/v2.0/token")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
            {
                { "client_id", clientId },
                { "scope", "offline_access Calendars.ReadWrite User.Read" },
                { "code", code },
                { "redirect_uri", redirectUri },
                { "grant_type", "authorization_code" },
                { "client_secret", clientSecret }
            })
        };

        var httpClient = new HttpClient();
        var tokenResponse = await httpClient.SendAsync(tokenRequest);
        var tokenContent = await tokenResponse.Content.ReadAsStringAsync();

        if (!tokenResponse.IsSuccessStatusCode)
            return BadRequest("Erro ao obter token da Microsoft.");

        var tokenData = JsonSerializer.Deserialize<JsonElement>(tokenContent);
        var accessToken = tokenData.GetProperty("access_token").GetString();
        var refreshToken = tokenData.GetProperty("refresh_token").GetString();
        var expiresIn = tokenData.GetProperty("expires_in").GetInt32();

        // Buscar e-mail do usuário conectado
        var userInfoRequest = new HttpRequestMessage(HttpMethod.Get, "https://graph.microsoft.com/v1.0/me");
        userInfoRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var userInfoResponse = await httpClient.SendAsync(userInfoRequest);
        var userInfoContent = await userInfoResponse.Content.ReadAsStringAsync();
        var userInfo = JsonSerializer.Deserialize<JsonElement>(userInfoContent);
        var microsoftEmail = userInfo.GetProperty("mail").GetString()
                    ?? userInfo.GetProperty("userPrincipalName").GetString()
                    ?? "desconhecido@microsoft.com";

        if (microsoftEmail.Contains("#EXT#"))
        {
            microsoftEmail = microsoftEmail.Replace("_", "@").Split("#EXT#")[0];
        }

        var user = await _userManager.FindByIdAsync(state);
        if (user == null) return Unauthorized();

        var credential = await _unitOfWork.MicrosoftCalendarCredentialRepository.GetByUserIdAsync(user.Id);
        if (credential == null)
        {
            credential = new MicrosoftCalendarCredential
            {
                UserId = user.Id,
                AccessToken = accessToken!,
                RefreshToken = refreshToken!,
                Expiration = DateTime.UtcNow.AddSeconds(expiresIn),
                MicrosoftEmail = microsoftEmail!
            };
            await _unitOfWork.MicrosoftCalendarCredentialRepository.AddOrUpdateAsync(credential);
        }
        else
        {
            credential.AccessToken = accessToken!;
            credential.RefreshToken = refreshToken!;
            credential.Expiration = DateTime.UtcNow.AddSeconds(expiresIn);
            credential.MicrosoftEmail = microsoftEmail!;
            await _unitOfWork.MicrosoftCalendarCredentialRepository.AddOrUpdateAsync(credential);
        }

        await _unitOfWork.SaveChangesAsync();

        var redirecFronttUri = _config["Front:RedirectFrontUri"];

        return Redirect(redirecFronttUri ?? "");
    }

    [HttpGet("status")]
    [Authorize]
    public async Task<IActionResult> GetConnectionStatus()
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail)) return Unauthorized();

        var user = await _userManager.FindByEmailAsync(userEmail);
        if (user is null) return Unauthorized();

        var credential = await _unitOfWork.MicrosoftCalendarCredentialRepository.GetByUserIdAsync(user.Id);
        if (credential == null || string.IsNullOrWhiteSpace(credential.MicrosoftEmail))
            return Ok(new MicrosoftConnectionStatusDto { IsConnected = false });

        return Ok(new MicrosoftConnectionStatusDto
        {
            IsConnected = true,
            MicrosoftEmail = credential.MicrosoftEmail
        });
    }

    [HttpDelete("disconnect")]
    [Authorize]
    public async Task<IActionResult> Disconnect()
    {
        var userEmail = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userEmail)) return Unauthorized();

        var user = await _userManager.FindByEmailAsync(userEmail);
        if (user is null) return Unauthorized();

        await _unitOfWork.MicrosoftCalendarCredentialRepository.DeleteByUserIdAsync(user.Id);
        await _unitOfWork.SaveChangesAsync();

        return Ok("Conta Microsoft desconectada com sucesso.");
    }
}
