using AzureCloudJanitor.Cli.Models;

namespace AzureCloudJanitor.Cli.Abstractions;

public interface IWasteCostEstimator
{
    MonthlyWasteEstimate Estimate(
        IReadOnlyCollection<OrphanedDiskResult> disks,
        IReadOnlyCollection<OrphanedNetworkInterfaceResult> networkInterfaces,
        IReadOnlyCollection<OrphanedPublicIpResult> publicIps);
}
