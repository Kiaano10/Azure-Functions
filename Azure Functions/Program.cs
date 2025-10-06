using ABCRetailWebApp.Services;
using Microsoft.Azure.Functions.Worker.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

var builder = FunctionsApplication.CreateBuilder(args);
var host = new HostBuilder()
    .ConfigureFunctionsWorkerDefaults()
    .ConfigureServices(services =>
    {
        string conn = Environment.GetEnvironmentVariable("AzureWebJobsStorage");
        services.AddSingleton(x => new TableStorageService(conn, "CustomerProfiles"));
        services.AddSingleton(x => new TableStorageService(conn, "ProductInfo"));
        services.AddSingleton(x => new TableStorageService(conn, "Orders"));
        services.AddSingleton(x => new BlobStorageService(conn, "product-images"));
        services.AddSingleton(x => new FileStorageService(conn, "contracts"));
        services.AddSingleton(x => new QueueStorageService(conn, "orderprocessingqueue"));
    })
    .Build();

host.Run();
builder.ConfigureFunctionsWebApplication();

// Application Insights isn't enabled by default. See https://aka.ms/AAt8mw4.
// builder.Services
//     .AddApplicationInsightsTelemetryWorkerService()
//     .ConfigureFunctionsApplicationInsights();

builder.Build().Run();
