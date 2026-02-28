using Azure;
using Azure.Core;
using Azure.ResourceManager;
using Azure.ResourceManager.Resources;
using AzureCloudJanitor.Cli.Abstractions;
using AzureCloudJanitor.Cli.Options;

namespace AzureCloudJanitor.Cli.Azure;

public sealed class AzureSubscriptionProvider(TokenCredential credential, ScanOptions scanOptions) : IAzureSubscriptionProvider
{
    public async Task<SubscriptionResource> GetSubscriptionAsync(CancellationToken cancellationToken)
    {
        var armClient = new ArmClient(credential);

        if (!string.IsNullOrWhiteSpace(scanOptions.SubscriptionId))
        {
            var subscriptionResourceId = new ResourceIdentifier($"/subscriptions/{scanOptions.SubscriptionId}");
            return armClient.GetSubscriptionResource(subscriptionResourceId);
        }

        return await armClient.GetDefaultSubscriptionAsync(cancellationToken);
    }
}
