namespace AzureCloudJanitor.Cli.Models;

public sealed record MonthlyWasteEstimate(
    decimal DiskMonthlyCost,
    decimal NetworkInterfaceMonthlyCost,
    decimal PublicIpMonthlyCost,
    decimal ManagedDiskCostPerGbMonthUsd,
    decimal NetworkInterfaceCostPerMonthUsd,
    decimal PublicIpCostPerMonthUsd)
{
    public decimal TotalMonthlyCost => DiskMonthlyCost + NetworkInterfaceMonthlyCost + PublicIpMonthlyCost;
}
