using Azure.ResourceManager.Network;
using AzureCloudJanitor.Cli.Abstractions;
using AzureCloudJanitor.Cli.Models;

namespace AzureCloudJanitor.Cli.Scanners;

public sealed class OrphanedNetworkInterfaceScanner(IAzureSubscriptionProvider subscriptionProvider)
    : IResourceScanner<OrphanedNetworkInterfaceResult>
{
    public async Task<IReadOnlyCollection<OrphanedNetworkInterfaceResult>> ScanAsync(CancellationToken cancellationToken)
    {
        var subscription = await subscriptionProvider.GetSubscriptionAsync(cancellationToken);
        var results = new List<OrphanedNetworkInterfaceResult>();

        foreach (NetworkInterfaceResource networkInterface in subscription.GetNetworkInterfaces())
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (networkInterface.Data.VirtualMachineId is not null)
            {
                continue;
            }

            results.Add(new OrphanedNetworkInterfaceResult(
                networkInterface.Data.Name,
                networkInterface.Id.ResourceGroupName ?? "Unknown",
                networkInterface.Data.Location?.ToString() ?? "Unknown"));
        }

        return results;
    }
}
