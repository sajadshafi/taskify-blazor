var builder = DistributedApplication.CreateBuilder(args);

// Add PostgreSQL database
var postgres = builder.AddPostgres("postgres")
    .WithDataVolume()
    .WithPgAdmin();

var taskifyDb = postgres.AddDatabase("taskifydb");

// Add API project
var apiService = builder.AddProject<Projects.Taskify_Api>("taskify-api")
    .WithReference(taskifyDb)
    .WaitFor(taskifyDb);

var uiService = builder.AddProject<Projects.Taskify_Web>("taskify-web")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
