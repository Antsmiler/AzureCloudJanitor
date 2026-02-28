using AzureCloudJanitor.Cli.Models;

namespace AzureCloudJanitor.Cli.Abstractions;

public interface IScanResultRenderer
{
    void Render(
        IReadOnlyCollection<OrphanedDiskResult> disks,
        IReadOnlyCollection<OrphanedNetworkInterfaceResult> networkInterfaces,
    IReadOnlyCollection<OrphanedPublicIpResult> publicIps,
    MonthlyWasteEstimate estimate);
}
