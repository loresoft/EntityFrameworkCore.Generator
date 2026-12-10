using System;
using Tracker.Core.Definitions;

// ReSharper disable once CheckNamespace
namespace Tracker.Core.Domain.Models;

public class EntityCreateModel<TKey> : IHaveIdentifier<TKey>, ITrackCreated, ITrackUpdated
{
    public TKey Id { get; set; } = default!;

    public DateTimeOffset Created { get; set; }

    public string? CreatedBy { get; set; }

    public DateTimeOffset Updated { get; set; }

    public string? UpdatedBy { get; set; }
}
