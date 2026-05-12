using System.Threading;
using System.Threading.Tasks;

namespace ARPlitka.Shared.Persistence.Application
{
    public interface IProjectStore<TProject>
    {
        Task SaveAsync(TProject project, CancellationToken cancellationToken);

        Task<TProject> LoadAsync(string projectId, CancellationToken cancellationToken);
    }
}
