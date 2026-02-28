namespace AzureCloudJanitor.Cli.Models;

public sealed record OrphanedNetworkInterfaceResult(
    string NetworkInterfaceName,
    string ResourceGroup,
    string Location);
