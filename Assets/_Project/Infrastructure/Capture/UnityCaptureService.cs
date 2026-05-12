using System;
using System.Threading;
using System.Threading.Tasks;
using ARPlitka.Features.Capture.Application;
using ARPlitka.Features.Capture.Domain;

namespace ARPlitka.Infrastructure.Capture
{
    public sealed class UnityCaptureService : ICaptureService
    {
        public Task<CaptureAsset> TakePhotoAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(CreatePlaceholder(CaptureKind.Photo));
        }

        public Task<CaptureAsset> StartVideoRecordingAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(CreatePlaceholder(CaptureKind.Video));
        }

        public Task<CaptureAsset> StopVideoRecordingAsync(CancellationToken cancellationToken)
        {
            return Task.FromResult(CreatePlaceholder(CaptureKind.Video));
        }

        private static CaptureAsset CreatePlaceholder(CaptureKind kind)
        {
            return new CaptureAsset(Guid.NewGuid().ToString("N"), kind, string.Empty, string.Empty);
        }
    }
}
