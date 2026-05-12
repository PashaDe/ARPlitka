using System.Threading;
using System.Threading.Tasks;

namespace ARPlitka.Shared.Networking.Application
{
    public interface IApiClient
    {
        Task<TResponse> PostAsync<TRequest, TResponse>(string route, TRequest request, CancellationToken cancellationToken);
    }

    public interface IUploadService
    {
        Task<string> UploadFileAsync(string localPath, string contentType, CancellationToken cancellationToken);
    }

    public interface IOfflineQueue
    {
        Task EnqueueAsync(string operationName, string payloadJson, CancellationToken cancellationToken);

        Task FlushAsync(CancellationToken cancellationToken);
    }
}
