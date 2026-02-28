using Azure;
using Azure.Core;
using Azure.Identity;
using AzureCloudJanitor.Cli.Abstractions;
using AzureCloudJanitor.Cli.Azure;
using AzureCloudJanitor.Cli.Models;
using AzureCloudJanitor.Cli.Options;
using AzureCloudJanitor.Cli.Rendering;
using AzureCloudJanitor.Cli.Scanners;
using AzureCloudJanitor.Cli.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Spectre.Console;

var builder = Host.CreateApplicationBuilder(args);
var positionalSubscriptionId = args.FirstOrDefault(static arg => !arg.StartsWith("-", StringComparison.Ordinal));
var configuredSubscriptionId = builder.Configuration["Scan:SubscriptionId"];
var subscriptionId = string.IsNullOrWhiteSpace(positionalSubscriptionId)
    ? configuredSubscriptionId
    : positionalSubscriptionId;

var pricingOptions = new PricingOptions(
    builder.Configuration.GetValue<decimal?>("Pricing:ManagedDiskCostPerGbMonthUsd")
        ?? PricingOptions.DefaultManagedDiskCostPerGbMonthUsd,
    builder.Configuration.GetValue<decimal?>("Pricing:NetworkInterfaceCostPerMonthUsd")
        ?? PricingOptions.DefaultNetworkInterfaceCostPerMonthUsd,
    builder.Configuration.GetValue<decimal?>("Pricing:PublicIpCostPerMonthUsd")
        ?? PricingOptions.DefaultPublicIpCostPerMonthUsd);

builder.Services.AddSingleton(new ScanOptions(subscriptionId));
builder.Services.AddSingleton(pricingOptions);
builder.Services.AddSingleton<TokenCredential, DefaultAzureCredential>();
builder.Services.AddSingleton<IAzureSubscriptionProvider, AzureSubscriptionProvider>();
builder.Services.AddSingleton<IResourceScanner<OrphanedDiskResult>, OrphanedDiskScanner>();
builder.Services.AddSingleton<IResourceScanner<OrphanedNetworkInterfaceResult>, OrphanedNetworkInterfaceScanner>();
builder.Services.AddSingleton<IResourceScanner<OrphanedPublicIpResult>, OrphanedPublicIpScanner>();
builder.Services.AddSingleton<IWasteCostEstimator, DefaultWasteCostEstimator>();
builder.Services.AddSingleton<IScanResultRenderer, SpectreScanResultRenderer>();

using var host = builder.Build();

var diskScanner = host.Services.GetRequiredService<IResourceScanner<OrphanedDiskResult>>();
var networkInterfaceScanner = host.Services.GetRequiredService<IResourceScanner<OrphanedNetworkInterfaceResult>>();
var publicIpScanner = host.Services.GetRequiredService<IResourceScanner<OrphanedPublicIpResult>>();
var wasteCostEstimator = host.Services.GetRequiredService<IWasteCostEstimator>();
var renderer = host.Services.GetRequiredService<IScanResultRenderer>();

try
{
    var disks = await diskScanner.ScanAsync(CancellationToken.None);
    var networkInterfaces = await networkInterfaceScanner.ScanAsync(CancellationToken.None);
    var publicIps = await publicIpScanner.ScanAsync(CancellationToken.None);
    var estimate = wasteCostEstimator.Estimate(disks, networkInterfaces, publicIps);

    renderer.Render(disks, networkInterfaces, publicIps, estimate);
}
catch (AuthenticationFailedException ex)
{
    AnsiConsole.MarkupLine($"[red]Authentication failed:[/] {Markup.Escape(ex.Message)}");
    Environment.ExitCode = 1;
}
catch (RequestFailedException ex)
{
    AnsiConsole.MarkupLine($"[red]Azure API request failed:[/] {Markup.Escape(ex.Message)}");
    Environment.ExitCode = 1;
}
