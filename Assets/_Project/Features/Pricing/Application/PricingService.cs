using System.Threading;
using System.Threading.Tasks;
using ARPlitka.Features.Pricing.Domain;
using ARPlitka.Shared.Networking.Application;

namespace ARPlitka.Features.Pricing.Application
{
    public sealed class PricingService
    {
        private readonly IApiClient _apiClient;

        public PricingService(IApiClient apiClient)
        {
            _apiClient = apiClient;
        }

        public Task<EstimateResponse> EstimateAsync(EstimateRequest request, CancellationToken cancellationToken)
        {
            return _apiClient.PostAsync<EstimateRequest, EstimateResponse>("/estimate", request, cancellationToken);
        }
    }
}
