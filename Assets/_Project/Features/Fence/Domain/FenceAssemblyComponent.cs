namespace ARPlitka.Features.Fence.Domain
{
    public sealed class FenceAssemblyComponent
    {
        public FenceAssemblyComponent(
            string id,
            FenceComponentKind kind,
            FenceModelReference model,
            FenceComponentTransform transform,
            FenceAppearance appearance,
            int order)
        {
            Id = id;
            Kind = kind;
            Model = model;
            Transform = transform ?? FenceComponentTransform.Identity;
            Appearance = appearance;
            Order = order;
        }

        public string Id { get; }

        public FenceComponentKind Kind { get; }

        public FenceModelReference Model { get; }

        public FenceComponentTransform Transform { get; }

        public FenceAppearance Appearance { get; }

        public int Order { get; }
    }
}
