using System.Reflection;
using Aspire.Hosting;
using Aspire.Hosting.Lifecycle;
using CatalystAspireApp.AppHost;
using CommunityToolkit.Aspire.Hosting.Dapr;

var builder = DistributedApplication.CreateBuilder(args);

builder.AddDapr();

string executingPath = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location) ?? throw new("Where am I?");

var cachePassword = builder.AddParameter("cache-password", "zxczxc123", secret: true);
var cache = builder
    .AddValkey("cache", 16379, cachePassword)
    // The image tag is pinned to an exact version and bumped by hand (Dependabot can't see tags in C#).
    .WithImageTag("9.2.1")
    .WithContainerName("workflow-state")
    .WithDataVolume("workflow-state-data")
    ;

var apiService = builder.AddDotnetProject("apiservice", "../CatalystAspireApp.ApiService/CatalystAspireApp.ApiService.csproj")
    .WithDaprSidecar(new DaprSidecarOptions
        {
            LogLevel = "debug",
            ResourcesPaths =
            [
                Path.Join(executingPath, "Resources"),
            ],
        }
    );

apiService.WaitFor(cache);

// Registered after WithDaprSidecar so the sidecar resource exists when the subscriber runs
// (see FlowDaprSidecarAnnotations.cs).
builder.Services.AddEventingSubscriber<FlowDaprSidecarAnnotations>();

builder
    // The image tag is pinned to an exact version and bumped by hand (Dependabot can't see tags in C#).
    .AddContainer("diagrid-dashboard", "ghcr.io/diagridio/diagrid-dashboard", "0.0.4")
    .WithContainerName("diagrid-dashboard")
    .WithBindMount(Path.Join(executingPath, "Resources"), "/app/components")
    .WithEnvironment("COMPONENT_FILE", "/app/components/statestore-dashboard.yaml")
    .WithEnvironment("APP_ID", "diagrid-dashboard")
    .WithHttpEndpoint(targetPort: 8080)
    .WithReference(cache)
    .WaitFor(cache)
    ;


builder.AddDotnetProject("webfrontend", "../CatalystAspireApp.Web/CatalystAspireApp.Web.csproj")
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
