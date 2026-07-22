using StudentManagement.Application.Common;
using StudentManagement.Application.Exceptions;
using StudentManagement.Application.Helper;
using StudentManagement.Domain.Enums;
using System.Text;
using System.Text.Json;

namespace StudentManagement.API.Middleware;

public class ExceptionMiddleware(
    RequestDelegate next,
    ILoggerService loggerService)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            var requestBody = await ReadRequestBody(context);
            requestBody = SanitizeRequest(context, requestBody);

            loggerService.Error(
                $"Exception: {ex.Message}{Environment.NewLine}" +
                $"Request: {requestBody}",
                EventTypeEnum.API);

            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception ex)
    {
        var (statusCode, errorMessage) = ex switch
        {
            NotFoundException =>
                (StatusCodes.Status404NotFound, ex.Message),

            RowsNotAffectedException =>
                (StatusCodes.Status400BadRequest, ex.Message),

            ValidationException =>
                (StatusCodes.Status400BadRequest, ex.Message),

            BadRequestException =>
            (StatusCodes.Status400BadRequest, ex.Message),

            _ =>
                (StatusCodes.Status500InternalServerError, "Internal server error")
        };

        context.Response.Clear();
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        await context.Response.WriteAsJsonAsync(new ResponseModel
        {
            StatusCode = statusCode,
            Error = errorMessage
        });
    }

    private static async Task<string> ReadRequestBody(HttpContext context)
    {
        context.Request.EnableBuffering();

        context.Request.Body.Position = 0;

        using var reader = new StreamReader(
            context.Request.Body,
            Encoding.UTF8,
            leaveOpen: true);

        var body = await reader.ReadToEndAsync();

        context.Request.Body.Position = 0;

        return body;
    }

    private static string SanitizeRequest(HttpContext context, string body)
    {
        if (string.IsNullOrWhiteSpace(body))
            return body;

        if (!context.Request.Path.Value!.Contains("login", StringComparison.OrdinalIgnoreCase))
            return body;

        try
        {
            var request = JsonSerializer.Deserialize<Dictionary<string, object?>>(body);

            if (request != null)
            {
                foreach (var key in request.Keys.ToList())
                {
                    if (key.Equals("Password", StringComparison.OrdinalIgnoreCase))
                    {
                        request[key] = "";
                    }
                }

                return JsonSerializer.Serialize(request);
            }
        }
        catch
        {
        }

        return body;
    }
}