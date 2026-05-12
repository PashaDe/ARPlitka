using System;
using System.Collections.Generic;

namespace ARPlitka.Features.Fence.Domain
{
    public sealed class FenceLine
    {
        private readonly List<FenceSegment> _segments = new List<FenceSegment>();

        public FenceLine(string id)
        {
            Id = string.IsNullOrWhiteSpace(id) ? Guid.NewGuid().ToString("N") : id;
        }

        public string Id { get; }

        public IReadOnlyList<FenceSegment> Segments => _segments;

        public void AddSegment(FenceSegment segment)
        {
            _segments.Add(segment ?? throw new ArgumentNullException(nameof(segment)));
        }
    }
}
