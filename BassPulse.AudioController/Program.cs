using BassPulse.AudioController.Models;
using BassPulse.AudioController.Services;
using BassPulse.GrainInterfaces.Constants;
using BassPulse.GrainInterfaces.QueueMessages;
using MassTransit;
using Microsoft.Extensions.Options;
using Serilog;
using System.Security.Authentication;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

try
{
    var builder = Host.CreateDefaultBuilder(args);

    builder.ConfigureServices((context, services) =>
    {
        services.Configure<RabbitMQSettings>(context.Configuration.GetSection("RabbitMQSettings"));

        services.AddMassTransit(x =>
        {
            x.AddConsumer<ExtractBassStemResultConsumer>();
            x.UsingRabbitMq((ctx, cfg) =>
            {
                var mqSettings = ctx
                    .GetRequiredService<IOptions<RabbitMQSettings>>()
                    .Value;

                cfg.Host(mqSettings.HostName, 5671, mqSettings.UserName, h =>
                {
                    h.Username(mqSettings.UserName);
                    h.Password(mqSettings.Password);

                    h.UseSsl(s =>
                    {
                        s.Protocol = SslProtocols.Tls12;
                    });
                });

                EndpointConvention.Map<ExtractBassStem>(new Uri($"queue:{mqSettings.ExtractBassStemQueueName}"));

                cfg.ReceiveEndpoint(mqSettings.ResultBassStemQueueName, ep =>
                {
                    ep.UseRawJsonDeserializer();
                    ep.ConfigureConsumer<ExtractBassStemResultConsumer>(ctx);
                });
            });
        });
    });

    builder
        .UseOrleans(silo =>
        {
            silo.UseLocalhostClustering()
                .AddAdoNetGrainStorage(
                    name: OrleansConstants.AdoStorageProviderName,
                    configureOptions: options =>
                    {
                        options.Invariant = "Npgsql";
                        options.ConnectionString = "Host=localhost;Port=5432;Database=basspulse;Username=bassliner;Password=bassliner";
                    }
                )
                .AddLogStorageBasedLogConsistencyProvider("LogStorage")
                .ConfigureLogging(logging => logging.AddConsole());
        })
        .UseConsoleLifetime();

    using IHost host = builder.Build();

    await host.RunAsync();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}