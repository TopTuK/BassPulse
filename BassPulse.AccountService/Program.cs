// https://github.com/serilog/serilog-aspnetcore
using BassPulse.AccountService.Services;
using BassPulse.AppDomain.Repository;
using Serilog;
using System;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.AddServiceDefaults();

    // Add services to the container.
    builder.Services.AddGrpc();

    // Add AppDbContext (BassLiner.AppDomain)
    builder.Services.AddDbContext<AppDbContext>();

    var app = builder.Build();
    
    app.MapDefaultEndpoints();
    app.MapGrpcService<AccountService>();
    app.MapGrpcService<ProjectService>();
    app.MapGet("/", () => "Account Service is alive");

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "Application terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}