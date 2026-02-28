using AzureCloudJanitor.Cli.Abstractions;
using AzureCloudJanitor.Cli.Models;
using Spectre.Console;

namespace AzureCloudJanitor.Cli.Rendering;

public sealed class SpectreScanResultRenderer : IScanResultRenderer
{
    public void Render(
        IReadOnlyCollection<OrphanedDiskResult> disks,
        IReadOnlyCollection<OrphanedNetworkInterfaceResult> networkInterfaces,
        IReadOnlyCollection<OrphanedPublicIpResult> publicIps,
        MonthlyWasteEstimate estimate)
    {
        RenderDisks(disks);
        AnsiConsole.WriteLine();

        RenderNetworkInterfaces(networkInterfaces);
        AnsiConsole.WriteLine();

        RenderPublicIps(publicIps);
        AnsiConsole.WriteLine();

        RenderMonthlyWasteSummary(estimate);
    }

    private static void RenderDisks(IReadOnlyCollection<OrphanedDiskResult> disks)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .Title("[bold yellow]Orphaned Managed Disks[/]");

        table.AddColumn("[bold]Disk Name[/]");
        table.AddColumn("[bold]Resource Group[/]");
        table.AddColumn(new TableColumn("[bold]Size (GB)[/]").RightAligned());

        foreach (var disk in disks.OrderBy(d => d.ResourceGroup).ThenBy(d => d.DiskName))
        {
            table.AddRow(disk.DiskName, disk.ResourceGroup, disk.SizeInGb.ToString());
        }

        if (disks.Count == 0)
        {
            AnsiConsole.MarkupLine("[green]No orphaned managed disks found.[/]");
            return;
        }

        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine($"[grey]Total orphaned disks:[/] [bold]{disks.Count}[/]");
    }

    private static void RenderNetworkInterfaces(IReadOnlyCollection<OrphanedNetworkInterfaceResult> networkInterfaces)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .Title("[bold yellow]Orphaned Network Interfaces[/]");

        table.AddColumn("[bold]NIC Name[/]");
        table.AddColumn("[bold]Resource Group[/]");
        table.AddColumn("[bold]Location[/]");

        foreach (var networkInterface in networkInterfaces.OrderBy(n => n.ResourceGroup).ThenBy(n => n.NetworkInterfaceName))
        {
            table.AddRow(networkInterface.NetworkInterfaceName, networkInterface.ResourceGroup, networkInterface.Location);
        }

        if (networkInterfaces.Count == 0)
        {
            AnsiConsole.MarkupLine("[green]No orphaned network interfaces found.[/]");
            return;
        }

        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine($"[grey]Total orphaned network interfaces:[/] [bold]{networkInterfaces.Count}[/]");
    }

    private static void RenderPublicIps(IReadOnlyCollection<OrphanedPublicIpResult> publicIps)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .Title("[bold yellow]Orphaned Public IP Addresses[/]");

        table.AddColumn("[bold]Public IP Name[/]");
        table.AddColumn("[bold]Resource Group[/]");
        table.AddColumn("[bold]Allocation[/]");

        foreach (var publicIp in publicIps.OrderBy(p => p.ResourceGroup).ThenBy(p => p.PublicIpName))
        {
            table.AddRow(publicIp.PublicIpName, publicIp.ResourceGroup, publicIp.AllocationMethod);
        }

        if (publicIps.Count == 0)
        {
            AnsiConsole.MarkupLine("[green]No orphaned public IP addresses found.[/]");
            return;
        }

        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine($"[grey]Total orphaned public IPs:[/] [bold]{publicIps.Count}[/]");
    }

    private static void RenderMonthlyWasteSummary(MonthlyWasteEstimate estimate)
    {
        var table = new Table()
            .Border(TableBorder.Rounded)
            .Title("[bold yellow]Estimated Monthly Waste (USD)[/]");

        table.AddColumn("[bold]Disks[/]");
        table.AddColumn("[bold]NICs[/]");
        table.AddColumn("[bold]Public IPs[/]");
        table.AddColumn(new TableColumn("[bold]Total[/]").RightAligned());

        table.AddRow(
            estimate.DiskMonthlyCost.ToString("C2"),
            estimate.NetworkInterfaceMonthlyCost.ToString("C2"),
            estimate.PublicIpMonthlyCost.ToString("C2"),
            $"[bold red]{estimate.TotalMonthlyCost:C2}[/]");

        AnsiConsole.Write(table);
        AnsiConsole.MarkupLine($"[grey]Assumptions: Disk ${estimate.ManagedDiskCostPerGbMonthUsd:F2}/GB-month, NIC ${estimate.NetworkInterfaceCostPerMonthUsd:F2}/month, Public IP ${estimate.PublicIpCostPerMonthUsd:F2}/month.[/]");
    }
}
