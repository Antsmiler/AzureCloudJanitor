namespace AzureCloudJanitor.Cli.Options;

public sealed record PricingOptions(
    decimal ManagedDiskCostPerGbMonthUsd,
    decimal NetworkInterfaceCostPerMonthUsd,
    decimal PublicIpCostPerMonthUsd)
{
    public const decimal DefaultManagedDiskCostPerGbMonthUsd = 0.05m;
    public const decimal DefaultNetworkInterfaceCostPerMonthUsd = 0.00m;
    public const decimal DefaultPublicIpCostPerMonthUsd = 3.65m;
}