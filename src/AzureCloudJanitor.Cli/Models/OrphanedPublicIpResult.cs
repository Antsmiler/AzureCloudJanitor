namespace AzureCloudJanitor.Cli.Models;

public sealed record OrphanedPublicIpResult(
    string PublicIpName,
    string ResourceGroup,
    string AllocationMethod);
