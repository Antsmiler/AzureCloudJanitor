# AzureCloudJanitor

`AzureCloudJanitor` is a .NET 8 global CLI tool that scans an Azure subscription for orphaned resources so you can reduce waste and save cost.

## Why this project

Cloud environments drift over time. Detached disks, unused network interfaces, and unassociated public IPs can quietly increase your monthly bill.

AzureCloudJanitor helps you:
- Find common orphaned Azure resources quickly
- See results in a clean terminal UI
- Estimate monthly cost impact from unused resources
- Start with safe visibility before cleanup automation

## Current scanners

- **Managed Disks**: `DiskState == Unattached`
- **Network Interfaces**: no VM association (`VirtualMachineId == null`)
- **Public IP Addresses**: no IP configuration association (`IPConfiguration == null`)

## Features

- .NET 8 console app with AOT-oriented project settings
- Azure authentication via `DefaultAzureCredential`
- Clean architecture with dependency injection (`Microsoft.Extensions.Hosting`)
- Separation of concerns:
  - Azure SDK scanning logic
  - Domain models and abstractions
  - Spectre.Console rendering
- Configurable monthly cost assumptions (CLI/config)

## Project structure

```text
src/AzureCloudJanitor.Cli/
  Abstractions/
  Azure/
  Models/
  Options/
  Rendering/
  Scanners/
  Services/
  Program.cs
  appsettings.json
```

## Prerequisites

- .NET SDK 8.0+
- Azure account with access to target subscription(s)
- One of the following authenticated contexts for `DefaultAzureCredential`:
  - Azure CLI (`az login`)
  - Visual Studio / VS Code Azure sign-in
  - Managed Identity (when running in Azure)
  - Environment variables (`AZURE_TENANT_ID`, `AZURE_CLIENT_ID`, `AZURE_CLIENT_SECRET`)

## Quick start (local)

1. Restore/build:

```bash
dotnet build ./src/AzureCloudJanitor.Cli/AzureCloudJanitor.Cli.csproj
```

2. Run with positional subscription id:

```bash
dotnet run --project ./src/AzureCloudJanitor.Cli -- <subscription-id>
```

3. Or run with config-style arguments:

```bash
dotnet run --project ./src/AzureCloudJanitor.Cli -- --Scan:SubscriptionId <subscription-id>
```

## Configuration

Default settings are in `src/AzureCloudJanitor.Cli/appsettings.json`:

```json
{
  "Scan": {
    "SubscriptionId": ""
  },
  "Pricing": {
    "ManagedDiskCostPerGbMonthUsd": 0.05,
    "NetworkInterfaceCostPerMonthUsd": 0.00,
    "PublicIpCostPerMonthUsd": 3.65
  }
}
```

### Override pricing from CLI

```bash
dotnet run --project ./src/AzureCloudJanitor.Cli -- \
  --Pricing:ManagedDiskCostPerGbMonthUsd 0.06 \
  --Pricing:NetworkInterfaceCostPerMonthUsd 0.00 \
  --Pricing:PublicIpCostPerMonthUsd 4.10
```

> Cost output is an estimate based on provided assumptions and does not query live Azure retail pricing.

## Build and install as a global tool

Pack:

```bash
dotnet pack ./src/AzureCloudJanitor.Cli/AzureCloudJanitor.Cli.csproj -c Release
```

Install from local package output:

```bash
dotnet tool install --global AzureCloudJanitor --add-source ./src/AzureCloudJanitor.Cli/bin/Release
```

Run:

```bash
azurecloudjanitor <subscription-id>
```

Update:

```bash
dotnet tool update --global AzureCloudJanitor --add-source ./src/AzureCloudJanitor.Cli/bin/Release
```

## AOT publish (optional)

```bash
dotnet publish ./src/AzureCloudJanitor.Cli/AzureCloudJanitor.Cli.csproj -c Release -r win-x64
```

The project is configured with AOT-friendly settings in the `.csproj`.

## Roadmap

- Additional orphan scanners (NSGs, route tables, snapshots, load balancer artifacts)
- Optional export formats (JSON/CSV)
- Policy-based filtering and exclusions
- Safe cleanup mode with confirmations

## Contributing

Contributions are welcome.

1. Fork the repository
2. Create a feature branch
3. Add/adjust tests where appropriate
4. Open a pull request with clear context and screenshots/terminal output when useful

## Security

Please avoid opening public issues for sensitive vulnerabilities. Prefer private disclosure to maintainers.

## License

Choose and add a license file (for example, MIT) before publishing publicly.
