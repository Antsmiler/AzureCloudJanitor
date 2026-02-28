namespace AzureCloudJanitor.Cli.Models;

public sealed record OrphanedDiskResult(
    string DiskName,
    string ResourceGroup,
    int SizeInGb);
