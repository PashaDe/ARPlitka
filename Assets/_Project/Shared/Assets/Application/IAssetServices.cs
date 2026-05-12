using System.Threading;
using System.Threading.Tasks;

namespace ARPlitka.Shared.Assets.Application
{
    public readonly struct RemoteAssetReference
    {
        public RemoteAssetReference(string id, string url, string versionHash)
        {
            Id = id;
            Url = url;
            VersionHash = versionHash;
        }

        public string Id { get; }

        public string Url { get; }

        public string VersionHash { get; }
    }

    public interface IRemoteAssetCache
    {
        Task<string> GetOrDownloadAsync(RemoteAssetReference asset, CancellationToken cancellationToken);

        Task EvictAsync(string assetId, CancellationToken cancellationToken);
    }

    public interface IRuntimeModelLoader<TModel>
    {
        Task<TModel> LoadModelAsync(RemoteAssetReference asset, CancellationToken cancellationToken);
    }

    public interface IRuntimeTextureLoader<TTexture>
    {
        Task<TTexture> LoadTextureAsync(RemoteAssetReference asset, CancellationToken cancellationToken);
    }
}
