using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Serilog;
using Serilog.Events;
using Serilog.Sinks.MSSqlServer;
using StudentManagement.Application.Common;
using StudentManagement.Application.Extensions;
using StudentManagement.Domain.Enums;
using System.Data;

namespace StudentManagement.Application.Helper;

public class LoggerService : ILoggerService
{
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ILogger _logger;

    public LoggerService(IConfiguration configuration, IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;

        var columnOptions = new ColumnOptions();

        columnOptions.Store.Remove(StandardColumn.Properties);
        columnOptions.Store.Remove(StandardColumn.MessageTemplate);

        columnOptions.Message.ColumnName = "LogMessage";

        columnOptions.AdditionalColumns =
        [
            new SqlColumn { ColumnName = nameof(LogContextModel.UserId), DataType = SqlDbType.BigInt },
            new SqlColumn { ColumnName = nameof(LogContextModel.EventType), DataType = SqlDbType.NVarChar, DataLength = 50 },
            new SqlColumn { ColumnName = nameof(LogContextModel.IPAddress), DataType = SqlDbType.NVarChar, DataLength = 50 },
            new SqlColumn { ColumnName = nameof(LogContextModel.APIType), DataType = SqlDbType.NVarChar, DataLength = 50 },
            new SqlColumn { ColumnName = nameof(LogContextModel.APIRoute), DataType = SqlDbType.NVarChar, DataLength = 200 },
            new SqlColumn { ColumnName = nameof(LogContextModel.StatusCode), DataType = SqlDbType.Int },
            new SqlColumn { ColumnName = nameof(LogContextModel.UserAgent), DataType = SqlDbType.NVarChar, DataLength = 200 }
        ];

        var sinkOptions = new MSSqlServerSinkOptions
        {
            TableName = configuration["Serilog:ErrorLogTableName"],
            AutoCreateSqlTable = true
        };

        _logger = new LoggerConfiguration()
           .MinimumLevel.Information()
           .Enrich.FromLogContext()
           .WriteTo.MSSqlServer(
               connectionString: configuration.GetConnectionString("DefaultConnection"),
               sinkOptions: sinkOptions,
               columnOptions: columnOptions
           )
           .CreateLogger();
    }


    public void Error(string message, EventTypeEnum eventType)
    {
        Log(message, eventType, LogEventLevel.Error);
    }

    private void Log(string message, EventTypeEnum eventType, LogEventLevel level)
    {
        var httpContext = _httpContextAccessor.HttpContext;

        var contextModel = new LogContextModel
        {
            UserId = httpContext?.User.GetUserIdFromClaim() ?? 1,
            EventType = eventType.ToString(),
            IPAddress = httpContext?.Connection?.RemoteIpAddress?.ToString() ?? string.Empty,
            APIType = httpContext?.Request?.Method ?? string.Empty,
            APIRoute = httpContext?.Request?.Path.Value ?? string.Empty,
            StatusCode = httpContext?.Response?.StatusCode,
            //UserAgent = httpContext?.Request?.Headers.UserAgent.ToString() ?? string.Empty
        };

        var logger = _logger
            .ForContext(nameof(LogContextModel.UserId), contextModel.UserId)
            .ForContext(nameof(LogContextModel.EventType), contextModel.EventType)
            .ForContext(nameof(LogContextModel.IPAddress), contextModel.IPAddress)
            .ForContext(nameof(LogContextModel.APIType), contextModel.APIType)
            .ForContext(nameof(LogContextModel.APIRoute), contextModel.APIRoute)
            .ForContext(nameof(LogContextModel.StatusCode), contextModel.StatusCode)
            .ForContext(nameof(LogContextModel.UserAgent), contextModel.UserAgent);

        logger.Write(level, message);
    }
}
