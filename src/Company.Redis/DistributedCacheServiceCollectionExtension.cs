using Company.Redis;
using Company.Telemetry;
using Microsoft.Extensions.Caching.StackExchangeRedis;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using OpenTelemetry.Trace;
using StackExchange.Redis;

#pragma warning disable IDE0130 // Namespace does not match folder structure
namespace Microsoft.Extensions.DependencyInjection;
#pragma warning restore IDE0130 // Namespace does not match folder structure

public static class DistributedCacheServiceCollectionExtension
{
    public static IHostApplicationBuilder AddCompanyRedisDistributedCache(this IHostApplicationBuilder builder)
    {
        builder
            .Services
            .AddOptionsWithValidateOnStart<DistributedCacheOptions>()
            .BindConfiguration(DistributedCacheOptions.SectionName)
            .Validate(options => !string.IsNullOrEmpty(options.Prefix), $"The configuration key {DistributedCacheOptions.SectionName}:{nameof(DistributedCacheOptions.Prefix)} cannot be null")
            .Validate(options => !string.IsNullOrEmpty(options.ConnectionString), $"The configuration key {DistributedCacheOptions.SectionName}:{nameof(DistributedCacheOptions.ConnectionString)} cannot be null")
            ;

        builder
            .Services
            .AddOptionsWithValidateOnStart<RedisCacheOptions>()
            .Configure<IOptions<DistributedCacheOptions>>((options, distributedCacheOptions) =>
            {
                options.InstanceName = distributedCacheOptions.Value.Prefix;
            })
            .Configure<IConnectionMultiplexer>((options, multiplexer) =>
            {
                options.ConnectionMultiplexerFactory = () => Task.FromResult(multiplexer);
            });

        builder
            .Services
            .AddSingleton<IConnectionMultiplexer>(sp =>
            {
                var distributedCacheOptions = sp.GetRequiredService<IOptions<DistributedCacheOptions>>().Value;

                var configurationOptions = ConfigurationOptions.Parse(distributedCacheOptions.ConnectionString);
                configurationOptions.LoggerFactory = sp.GetRequiredService<ILoggerFactory>();

                // AbortOnConnectFail : (Recommended to set to false by Azure docs and others)
                // When set to true, the connection can't reconnect after a network failure.
                // Set to false and let StackExchange.Redis reconnect automatically.
                configurationOptions.AbortOnConnectFail = false;

                return ConnectionMultiplexer.Connect(configurationOptions);
            });

        builder.Services.AddStackExchangeRedisCache(_ => { });

        if (CompanyOpenTelemetry.IsCompanyOtelEnabled())
        {
            builder
                .Services
                .AddOpenTelemetry()
                .WithTracing(tracing => tracing.AddRedisInstrumentation(options => options.SetVerboseDatabaseStatements = true));
        }

        return builder;
    }

    public static IHostApplicationBuilder AddCoreRedisDistributedCache(this IHostApplicationBuilder builder, Action<DistributedCacheOptions> configure)
    {
        builder.AddCompanyRedisDistributedCache();

        builder
            .Services
            .Configure(configure);

        return builder;
    }
}
