namespace AzureCloudJanitor.Cli.Abstractions;

public interface IResourceScanner<T>
{
    Task<IReadOnlyCollection<T>> ScanAsync(CancellationToken cancellationToken);
}
