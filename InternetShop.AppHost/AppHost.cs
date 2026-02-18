var builder = DistributedApplication.CreateBuilder(args);

var apiService = builder.AddProject<Projects.InternetShop_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

builder.AddProject<Projects.InternetShop_Web>("webfrontend")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
