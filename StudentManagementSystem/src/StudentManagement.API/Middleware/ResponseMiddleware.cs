using StudentManagement.Application.Common;
using StudentManagement.Application.Exceptions;
using System.Text.Json;

namespace StudentManagement.API.Middleware;

public class ResponseMiddleware(RequestDelegate next)
{

    //public async Task InvokeAsync(HttpContext context)
    //{
    //    var originalBody = context.Response.Body;

    //    using var memoryStream = new MemoryStream();
    //    context.Response.Body = memoryStream;

    //    try
    //    {
    //        await next(context);

    //        memoryStream.Position = 0;

    //        // If response is not JSON, return it as-is.
    //        if (string.IsNullOrEmpty(context.Response.ContentType) ||
    //            !context.Response.ContentType.Contains("application/json", StringComparison.OrdinalIgnoreCase))
    //        {
    //            context.Response.Body = originalBody;

    //            //memoryStream.Position = 0;
    //            await memoryStream.CopyToAsync(originalBody);

    //            return;
    //        }

    //        // Read response body
    //        var responseBody = await new StreamReader(memoryStream).ReadToEndAsync();

    //        object? response = null;

    //        if (!string.IsNullOrWhiteSpace(responseBody))
    //        {
    //            response = JsonSerializer.Deserialize<object>(responseBody);
    //        }

    //        var wrapper = new ResponseModel
    //        {
    //            StatusCode = context.Response.StatusCode,
    //            Response = response
    //        };

    //        // Restore original response stream
    //        context.Response.Body = originalBody;

    //        context.Response.ContentType = "application/json";

    //        // Write wrapped response
    //        await context.Response.WriteAsJsonAsync(wrapper);
    //    }
    //    catch (Exception ex)
    //    {
    //        context.Response.Body = originalBody;
    //        context.Response.Clear();

    //        var (statusCode, errorMessage) = ex switch
    //        {
    //            NotFoundException =>
    //                (StatusCodes.Status404NotFound, ex.Message),

    //            RowsNotAffectedException =>
    //                (StatusCodes.Status400BadRequest, ex.Message),

    //            ValidationException =>
    //                (StatusCodes.Status400BadRequest, ex.Message),

    //            BadHttpRequestException =>
    //                (StatusCodes.Status400BadRequest, ex.Message),

    //            _ =>
    //                (StatusCodes.Status500InternalServerError, "Internal server error")
    //        };

    //        context.Response.StatusCode = statusCode;
    //        context.Response.ContentType = "application/json";

    //        var wrapper = new ResponseModel
    //        {
    //            StatusCode = statusCode,
    //            Error = errorMessage
    //        };

    //        await context.Response.WriteAsJsonAsync(wrapper);
    //    }
    //    finally
    //    {
    //        // Always restore the original response stream
    //        context.Response.Body = originalBody;
    //    }
    //}

    public async Task InvokeAsync(HttpContext context)
    {
        var originalBody = context.Response.Body;

        using var memoryStream = new MemoryStream();
        context.Response.Body = memoryStream;

        try
        {
            await next(context);

            memoryStream.Position = 0;

            if (string.IsNullOrEmpty(context.Response.ContentType) ||
                !context.Response.ContentType.Contains("application/json", StringComparison.OrdinalIgnoreCase))
            {
                context.Response.Body = originalBody;
                await memoryStream.CopyToAsync(originalBody);
                return;
            }

            var responseBody = await new StreamReader(memoryStream).ReadToEndAsync();

            object? response = null;

            if (!string.IsNullOrWhiteSpace(responseBody))
            {
                response = JsonSerializer.Deserialize<object>(responseBody);
            }

            var wrapper = new ResponseModel
            {
                StatusCode = context.Response.StatusCode,
                Response = response
            };

            context.Response.Body = originalBody;
            context.Response.ContentType = "application/json";

            await context.Response.WriteAsJsonAsync(wrapper);
        }
        finally
        {
            context.Response.Body = originalBody;
        }
    }
}
