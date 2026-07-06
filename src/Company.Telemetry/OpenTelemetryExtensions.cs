using System.Text.Json;
using Company.Telemetry;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using OpenTelemetry;
using OpenTelemetry.Metrics;
using OpenTelemetry.Trace;

#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace Microsoft.Extensions.Hosting;
#pragma warning restore IDE0130 // Namespace does not match folder structure

public static class OpenTelemetryExtensions
{
    // The Following namespace are reponsible for a gigantic amount of log, so we elevate their Minimum LogLevel to Warning.
    public static readonly string[] LoggerCategoryNameToWarning = [
        "Azure.Identity",
        "System.Net.Http.HttpClient.OtlpLogExporter",
        "System.Net.Http.HttpClient.OtlpMetricExporter",
        "System.Net.Http.HttpClient.OtlpTraceExporter",
    ];

    public static IHostApplicationBuilder AddCompanyOpenTelemetry(this IHostApplicationBuilder builder)
    {
        if (!CompanyOpenTelemetry.IsCompanyOtelEnabled())
        {
            builder.AddCompanyLegacyTelemetry();

            return builder;
        }

        builder.Services.AddSingleton<CompanyResourceDetector>();

        builder.Services.Configure<LoggerFilterOptions>(options =>
        {
            // We're adding this filter only if it doesn't already exist, to avoid overriding user preferences.
            foreach (var categoryName in LoggerCategoryNameToWarning)
            {
                if (!options.Rules.Any(rule => rule.CategoryName == categoryName))
                {
                    options.AddFilter(categoryName, LogLevel.Warning);
                }
            }
        });

        builder.Logging.AddOpenTelemetry(logging =>
        {
            logging.IncludeFormattedMessage = true;
            logging.IncludeScopes = true;
            logging.ParseStateValues = true;
        });

        builder.Services
            .AddOpenTelemetry()
            .ConfigureResource(resource =>
            {
                resource.AddDetector(sp => sp.GetRequiredService<CompanyResourceDetector>());
            })
            .WithMetrics(metrics =>
            {
                metrics
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation()
                    .AddRuntimeInstrumentation();
            })
            .WithTracing(tracing =>
            {
                tracing
                    .AddSource(builder.Environment.ApplicationName)
                    .AddAspNetCoreInstrumentation()
                    .AddHttpClientInstrumentation();
            })
            .UseOtlpExporter();

        return builder;
    }

    public static IHostApplicationBuilder AddCompanyLegacyTelemetry(this IHostApplicationBuilder builder)
    {
        if (!builder.Environment.IsDevelopment())
        {
            builder.Services.AddLogging(loggingBuilder =>
            {
                loggingBuilder.AddJsonConsole(jsonConsoleFormatterOptions =>
                {
                    jsonConsoleFormatterOptions.IncludeScopes = true;
                    jsonConsoleFormatterOptions.JsonWriterOptions = new JsonWriterOptions { Indented = false };
                    jsonConsoleFormatterOptions.UseUtcTimestamp = true;
                    jsonConsoleFormatterOptions.TimestampFormat = "yyyy-MM-ddTHH:mm:ssZ";
                });
            });
        }

        builder.Services.Configure<LoggerFilterOptions>(options =>
        {
            // We're adding this filter only if it doesn't already exist, to avoid overriding user preferences.
            foreach (var categoryName in LoggerCategoryNameToWarning)
            {
                if (!options.Rules.Any(rule => rule.CategoryName == categoryName))
                {
                    options.AddFilter(categoryName, LogLevel.Warning);
                }
            }
        });

        return builder;
    }
}
