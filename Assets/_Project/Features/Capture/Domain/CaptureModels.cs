namespace ARPlitka.Features.Capture.Domain
{
    public enum CaptureKind
    {
        Photo = 0,
        Video = 1
    }

    public sealed class CaptureAsset
    {
        public CaptureAsset(string id, CaptureKind kind, string localPath, string remoteUrl)
        {
            Id = id;
            Kind = kind;
            LocalPath = localPath;
            RemoteUrl = remoteUrl;
        }

        public string Id { get; }

        public CaptureKind Kind { get; }

        public string LocalPath { get; }

        public string RemoteUrl { get; }
    }
}
