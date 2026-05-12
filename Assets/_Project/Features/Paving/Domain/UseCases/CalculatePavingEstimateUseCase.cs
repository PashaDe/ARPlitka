namespace ARPlitka.Features.Paving.Domain.UseCases
{
    public sealed class CalculatePavingEstimateUseCase
    {
        public PavingEstimate Execute(PavingPolygon polygon, float wasteFactor = 1.07f)
        {
            return PavingEstimate.FromPolygon(polygon, wasteFactor);
        }
    }
}
