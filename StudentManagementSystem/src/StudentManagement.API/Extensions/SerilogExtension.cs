//using Serilog;

//namespace StudentManagement.API.Extensions;

///// <summary>
///// Extension methods for configuring Serilog structured logging.
///// </summary>
//public static class SerilogExtension
//{
//    /// <summary>
//    /// Configures Serilog to write to the Console and a rolling log file.
//    /// Should be called as early as possible on the <see cref="WebApplicationBuilder"/>.
//    /// </summary>
//    public static WebApplicationBuilder AddSerilogLogging(this WebApplicationBuilder builder)
//    {
//        builder.Host.UseSerilog((context, services, loggerConfig) =>
//        {
//            loggerConfig
//                .ReadFrom.Configuration(context.Configuration)
//                .ReadFrom.Services(services)
//                .Enrich.FromLogContext()
//                .Enrich.WithMachineName()
//                .WriteTo.Console()
//                .WriteTo.File(
//                    path: "logs/studentmgmt-.log",
//                    rollingInterval: RollingInterval.Day,
//                    retainedFileCountLimit: 7,
//                    outputTemplate: "{Timestamp:yyyy-MM-dd HH:mm:ss.fff zzz} [{Level:u3}] {Message:lj}{NewLine}{Exception}");
//        });

//        return builder;
//    }
//}
