using Azure.ResourceManager.Compute;
using Azure.ResourceManager.Compute.Models;
using AzureCloudJanitor.Cli.Abstractions;
using AzureCloudJanitor.Cli.Models;

namespace AzureCloudJanitor.Cli.Scanners;

public sealed class OrphanedDiskScanner(IAzureSubscriptionProvider subscriptionProvider)
    : IResourceScanner<OrphanedDiskResult>
{
    public async Task<IReadOnlyCollection<OrphanedDiskResult>> ScanAsync(CancellationToken cancellationToken)
    {
        var results = new List<OrphanedDiskResult>();

        var subscription = await subscriptionProvider.GetSubscriptionAsync(cancellationToken);

        foreach (ManagedDiskResource disk in subscription.GetManagedDisks())
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (disk.Data.DiskState != DiskState.Unattached)
            {
                continue;
            }

            results.Add(new OrphanedDiskResult(
                disk.Data.Name,
                disk.Id.ResourceGroupName ?? "Unknown",
                disk.Data.DiskSizeGB ?? 0));
        }

        return results;
    }
}
