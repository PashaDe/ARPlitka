using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using ARPlitka.Features.Catalog.Domain;

namespace ARPlitka.Features.Catalog.Application
{
    public interface ICatalogService
    {
        Task<IReadOnlyList<CatalogItem>> GetItemsAsync(CatalogItemKind kind, CancellationToken cancellationToken);
    }
}
