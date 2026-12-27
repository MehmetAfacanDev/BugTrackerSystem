using System.Diagnostics;
using BugTracker.Api.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Npgsql;

namespace BugTracker.Api.Middlewares;

// Bütün hataları tek yerde yakalar ve tek tip ProblemDetails (JSON) döner
public class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            var (status, detail) = ex switch
            {
                BusinessRuleException => (400, ex.Message),
                UnauthorizedException => (401, ex.Message),
                ForbiddenException => (403, ex.Message),
                NotFoundException => (404, ex.Message),
                // Aynı anda gelen iki kayıt benzersiz indekse takılırsa
                DbUpdateException { InnerException: PostgresException { SqlState: "23505" } } => (400, "Bu kayıt zaten var."),
                _ => (500, "İşleminiz şu anda gerçekleştirilemiyor.")
            };

            var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
            if (status == 500)
                _logger.LogError(ex, "Beklenmeyen hata. TraceId: {TraceId}", traceId);
            else
                _logger.LogWarning("İstek reddedildi ({Status}): {Detail} TraceId: {TraceId}", status, detail, traceId);

            var problem = new ProblemDetails
            {
                Status = status,
                Title = status == 500 ? "Sunucu hatası" : "İstek işlenemedi",
                Detail = detail,
                Instance = context.Request.Path
            };
            problem.Extensions["traceId"] = traceId;

            context.Response.StatusCode = status;
            await context.Response.WriteAsJsonAsync(problem, options: null, contentType: "application/problem+json");
        }
    }
}
