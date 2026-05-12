using System;
using System.Collections.Generic;

namespace ARPlitka.Features.Fence.Domain
{
    public sealed class FenceAssembly
    {
        private readonly List<FenceAssemblyComponent> _components;

        public FenceAssembly(string id, FenceAssemblyKind kind, IEnumerable<FenceAssemblyComponent> components)
        {
            Id = string.IsNullOrWhiteSpace(id) ? Guid.NewGuid().ToString("N") : id;
            Kind = kind;
            _components = components == null
                ? new List<FenceAssemblyComponent>()
                : new List<FenceAssemblyComponent>(components);
            _components.Sort((left, right) => left.Order.CompareTo(right.Order));
        }

        public string Id { get; }

        public FenceAssemblyKind Kind { get; }

        public IReadOnlyList<FenceAssemblyComponent> Components => _components;
    }
}
