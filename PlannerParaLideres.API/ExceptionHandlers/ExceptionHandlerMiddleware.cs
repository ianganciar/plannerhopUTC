using PlannerParaLideres.Shared.DTOs.ErrorDtos;
using System.Net;
using System.Text.Json;

namespace PlannerParaLideres.API.ExceptionHandlers;

public class ExceptionHandlerMiddleware
{
    private readonly RequestDelegate _next;


    public ExceptionHandlerMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        context.Response.ContentType = "application/json";

        // 🔹 Força o status HTTP correto para erros internos
        context.Response.StatusCode = (int)HttpStatusCode.InternalServerError;

        var response = new ErrorMessageDto
        {
            Message = "Ocorreu um erro interno no servidor.",
            Details = [exception.Message]
        };

        await context.Response.WriteAsync(JsonSerializer.Serialize(response));
    }

}
