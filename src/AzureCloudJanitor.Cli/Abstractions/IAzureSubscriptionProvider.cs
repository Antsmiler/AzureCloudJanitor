using Azure.ResourceManager.Resources;

namespace AzureCloudJanitor.Cli.Abstractions;

public interface IAzureSubscriptionProvider
{
    Task<SubscriptionResource> GetSubscriptionAsync(CancellationToken cancellationToken);
}
