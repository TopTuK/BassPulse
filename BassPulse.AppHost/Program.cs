var builder = DistributedApplication.CreateBuilder(args);

// Start frontend
var front = builder.AddNpmApp("front", "../webapp", "dev");

// Start Account Service
var accountService = builder.AddProject<Projects.BassPulse_AccountService>("accountservice");

// Start Audio controller service
var audioControllerService = builder.AddProject<Projects.BassPulse_AudioController>("audiocontroller");

// Start Python  stem service
//var stemService = builder.AddPythonProject("stemService", "../BassPulse.StemService", "main.py");
#pragma warning disable ASPIREHOSTINGPYTHON001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.
var stemService = builder.AddPythonApp("stemService", "../BassPulse.StemService", scriptPath: "main.py");
#pragma warning restore ASPIREHOSTINGPYTHON001 // Type is for evaluation purposes only and is subject to change or removal in future updates. Suppress this diagnostic to proceed.

// Start WebAPI service
var webapi = builder
    .AddProject<Projects.BassPulse_WebApi>("basspulse-webapi")
    .WithReference(front)
    .WithReference(accountService)
    .WithReference(stemService)
    .WithReference(audioControllerService);

builder
    .Build()
    .Run();
