using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using PlannerParaLideres.Domain.Entities.Google;
using PlannerParaLideres.Domain.Entities;
using PlannerParaLideres.Infrastructure.Persistence.UnitOfWork;
using System.Security.Claims;
using System.Text.Json;
using PlannerParaLideres.Shared.DTOs.GoogleCalendarDtos;
using System.Net.Http.Headers;
using Microsoft.AspNetCore.Authorization;

namespace PlannerParaLideres.API.Controllers;

[Route("api/google-auth")]
[ApiController]
public class GoogleAuthController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly UserManager<AppUser> _userManager;
    private readonly IUnitOfWork _unitOfWork;

    public GoogleAuthController(IConfiguration config, UserManager<AppUser> userManager, IUnitOfWork unitOfWork)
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

        var clientId = _config["Google:ClientId"];
        var redirectUri = _config["Google:RedirectUri"];
        var scope = "https://www.googleapis.com/auth/calendar https://www.googleapis.com/auth/userinfo.email";


        // Inclui o UserId no parâmetro state
        var url = $"https://accounts.google.com/o/oauth2/v2/auth" +
                  $"?response_type=code" +
                  $"&client_id={clientId}" +
                  $"&redirect_uri={redirectUri}" +
                  $"&scope={scope}" +
                  $"&access_type=offline" +
                  $"&prompt=consent" +
                  $"&state={user.Id}";

        return Ok(new GoogleAuthUrlDto { Url = url });
    }

    [HttpGet("callback")]
    public async Task<IActionResult> Callback([FromQuery] string code, [FromQuery] string state)
    {
        var clientId = _config["Google:ClientId"];
        var clientSecret = _config["Google:ClientSecret"];
        var redirectUri = _config["Google:RedirectUri"];

        // 1. Troca o code pelo access_token
        var tokenRequest = new HttpRequestMessage(HttpMethod.Post, "https://oauth2.googleapis.com/token")
        {
            Content = new FormUrlEncodedContent(new Dictionary<string, string>
        {
            { "code", code },
            { "client_id", clientId },
            { "client_secret", clientSecret },
            { "redirect_uri", redirectUri },
            { "grant_type", "authorization_code" }
        })
        };

        var httpClient = new HttpClient();
        var tokenResponse = await httpClient.SendAsync(tokenRequest);
        var tokenContent = await tokenResponse.Content.ReadAsStringAsync();

        if (!tokenResponse.IsSuccessStatusCode)
            return BadRequest("Erro ao obter token do Google.");

        var tokenData = JsonSerializer.Deserialize<JsonElement>(tokenContent);
        var accessToken = tokenData.GetProperty("access_token").GetString();
        var refreshToken = tokenData.GetProperty("refresh_token").GetString();
        var expiresIn = tokenData.GetProperty("expires_in").GetInt32();

        // 2. Pega o e-mail da conta Google
        var userInfoRequest = new HttpRequestMessage(HttpMethod.Get, "https://www.googleapis.com/oauth2/v2/userinfo");
        userInfoRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var userInfoResponse = await httpClient.SendAsync(userInfoRequest);
        var userInfoContent = await userInfoResponse.Content.ReadAsStringAsync();

        if (!userInfoResponse.IsSuccessStatusCode)
            return BadRequest("Erro ao obter informações do Google.");

        var userInfo = JsonSerializer.Deserialize<JsonElement>(userInfoContent);
        var googleEmail = userInfo.GetProperty("email").GetString();

        // 3. Recupera o usuário logado do sistema via state
        var userId = state;
        var user = await _userManager.FindByIdAsync(userId);
        if (user is null)
            return Unauthorized("Usuário do sistema não encontrado.");

        // 4. Salva ou atualiza a credencial
        var credential = await _unitOfWork.GoogleCalendarCredentialRepository.GetByUserIdAsync(user.Id);

        if (credential is null)
        {
            credential = new GoogleCalendarCredential
            {
                UserId = user.Id,
                AccessToken = accessToken!,
                RefreshToken = refreshToken!,
                Expiration = DateTime.UtcNow.AddSeconds(expiresIn),
                GoogleEmail = googleEmail!
            };

            await _unitOfWork.GoogleCalendarCredentialRepository.AddOrUpdateAsync(credential);
        }
        else
        {
            credential.AccessToken = accessToken!;
            credential.RefreshToken = refreshToken!;
            credential.Expiration = DateTime.UtcNow.AddSeconds(expiresIn);
            credential.GoogleEmail = googleEmail!;

            await _unitOfWork.GoogleCalendarCredentialRepository.AddOrUpdateAsync(credential);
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

        var credential = await _unitOfWork.GoogleCalendarCredentialRepository.GetByUserIdAsync(user.Id);

        if (credential == null || string.IsNullOrWhiteSpace(credential.GoogleEmail))
            return Ok(new GoogleConnectionStatusDto { IsConnected = false });

        return Ok(new GoogleConnectionStatusDto
        {
            IsConnected = true,
            GoogleEmail = credential.GoogleEmail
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

        await _unitOfWork.GoogleCalendarCredentialRepository.DeleteByUserIdAsync(user.Id);
        await _unitOfWork.SaveChangesAsync();

        return Ok("Conta Google desconectada com sucesso.");
    }



}
