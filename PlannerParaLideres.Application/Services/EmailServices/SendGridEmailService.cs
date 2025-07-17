//using Microsoft.Extensions.Configuration;
//using SendGrid;
//using SendGrid.Helpers.Mail;

//namespace PlannerParaLideres.Application.Services.EmailServices;

//public class SendGridEmailService : IEmailService
//{
//    private readonly IConfiguration _configuration;

//    public SendGridEmailService(IConfiguration configuration)
//    {
//        _configuration = configuration;
//    }

//    public async Task SendAsync(string toEmail, string subject, string body)
//    {
//        var apiKey = _configuration["SendGrid:ApiKey"];
//        var fromEmail = _configuration["SendGrid:FromEmail"];
//        var fromName = _configuration["SendGrid:FromName"] ?? "Planner para Líderes";

//        var client = new SendGridClient(apiKey);
//        var from = new EmailAddress(fromEmail, fromName);
//        var to = new EmailAddress(toEmail);
//        var msg = MailHelper.CreateSingleEmail(from, to, subject, body, null);

//        var response = await client.SendEmailAsync(msg);

//        if ((int)response.StatusCode >= 400)
//        {
//            throw new Exception($"Erro ao enviar email: {response.StatusCode}");
//        }
//    }
//}
