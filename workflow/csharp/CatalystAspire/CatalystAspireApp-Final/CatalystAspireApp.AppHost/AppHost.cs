using Diagrid.Aspire.Hosting.Catalyst;

var builder = DistributedApplication.CreateBuilder(args);

var catalystProject = builder.AddCatalystProject("catalyst-aspire")
    .WithCatalystKvStore();

var apiService = builder.AddDotnetProject("apiservice", "../CatalystAspireApp.ApiService/CatalystAspireApp.ApiService.csproj")
    .WithCatalyst(catalystProject);

builder.AddDotnetProject("webfrontend", "../CatalystAspireApp.Web/CatalystAspireApp.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
