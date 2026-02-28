using Azure.ResourceManager.Network;
using AzureCloudJanitor.Cli.Abstractions;
using AzureCloudJanitor.Cli.Models;

namespace AzureCloudJanitor.Cli.Scanners;

public sealed class OrphanedPublicIpScanner(IAzureSubscriptionProvider subscriptionProvider)
    : IResourceScanner<OrphanedPublicIpResult>
{
    public async Task<IReadOnlyCollection<OrphanedPublicIpResult>> ScanAsync(CancellationToken cancellationToken)
    {
        var subscription = await subscriptionProvider.GetSubscriptionAsync(cancellationToken);
        var results = new List<OrphanedPublicIpResult>();

        foreach (PublicIPAddressResource publicIp in subscription.GetPublicIPAddresses())
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (publicIp.Data.IPConfiguration is not null)
            {
                continue;
            }

            results.Add(new OrphanedPublicIpResult(
                publicIp.Data.Name,
                publicIp.Id.ResourceGroupName ?? "Unknown",
                publicIp.Data.PublicIPAllocationMethod?.ToString() ?? "Unknown"));
        }

        return results;
    }
}
