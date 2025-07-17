namespace PlannerParaLideres.Application.Services.EmailServices;

public interface IEmailService
{
    Task SendAsync(string toEmail, string subject, string body);
}
