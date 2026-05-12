using System.Threading;
using System.Threading.Tasks;
using ARPlitka.Features.Capture.Domain;

namespace ARPlitka.Features.Capture.Application
{
    public interface ICaptureService
    {
        Task<CaptureAsset> TakePhotoAsync(CancellationToken cancellationToken);

        Task<CaptureAsset> StartVideoRecordingAsync(CancellationToken cancellationToken);

        Task<CaptureAsset> StopVideoRecordingAsync(CancellationToken cancellationToken);
    }
}
