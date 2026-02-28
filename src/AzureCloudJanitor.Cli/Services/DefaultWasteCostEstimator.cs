using AzureCloudJanitor.Cli.Abstractions;
using AzureCloudJanitor.Cli.Models;
using AzureCloudJanitor.Cli.Options;

namespace AzureCloudJanitor.Cli.Services;

public sealed class DefaultWasteCostEstimator(PricingOptions pricingOptions) : IWasteCostEstimator
{
    public MonthlyWasteEstimate Estimate(
        IReadOnlyCollection<OrphanedDiskResult> disks,
        IReadOnlyCollection<OrphanedNetworkInterfaceResult> networkInterfaces,
        IReadOnlyCollection<OrphanedPublicIpResult> publicIps)
    {
        var diskCost = disks.Sum(d => d.SizeInGb) * pricingOptions.ManagedDiskCostPerGbMonthUsd;
        var networkInterfaceCost = networkInterfaces.Count * pricingOptions.NetworkInterfaceCostPerMonthUsd;
        var publicIpCost = publicIps.Count * pricingOptions.PublicIpCostPerMonthUsd;

        return new MonthlyWasteEstimate(
            decimal.Round(diskCost, 2),
            decimal.Round(networkInterfaceCost, 2),
            decimal.Round(publicIpCost, 2),
            pricingOptions.ManagedDiskCostPerGbMonthUsd,
            pricingOptions.NetworkInterfaceCostPerMonthUsd,
            pricingOptions.PublicIpCostPerMonthUsd);
    }
}
