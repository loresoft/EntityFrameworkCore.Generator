using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;

using Tracker.Split.Shared.Domain;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Core.Domain.Mapping;

/// <summary>
/// Maps <see cref="Tracker.Split.Shared.Domain.Models.StatusUpdateModel" /> instances to <see cref="Tracker.Split.Core.Data.Entities.Status" /> instances.
/// </summary>
[RegisterSingleton]
internal sealed class StatusUpdateModelToStatusMapper
    : IMapper<StatusUpdateModel, Tracker.Split.Core.Data.Entities.Status>
{
    /// <summary>
    /// The projection expression used by <see cref="ProjectTo"/>.
    /// </summary>
    private static readonly Expression<Func<StatusUpdateModel, Tracker.Split.Core.Data.Entities.Status>> Projection = src => new Tracker.Split.Core.Data.Entities.Status
    {
        #region Generated Projections
        Id = src.Id,
        Name = src.Name,
        Description = src.Description,
        DisplayOrder = src.DisplayOrder,
        IsActive = src.IsActive,
        Created = src.Created,
        CreatedBy = src.CreatedBy,
        Updated = src.Updated,
        UpdatedBy = src.UpdatedBy,
        RowVersion = src.RowVersion,
        #endregion

        // add custom projections below, outside the generated region, so they are kept on regeneration
        // keep them in sync with Map, and use only expressions the database provider can translate
        // e.g. Id = src.Id,
    };

    /// <inheritdoc />
    [return: NotNullIfNotNull(nameof(source))]
    public Tracker.Split.Core.Data.Entities.Status? Map(StatusUpdateModel? source)
    {
        if (source is null)
            return default;

        var destination = new Tracker.Split.Core.Data.Entities.Status();
        Map(source, destination);

        return destination;
    }

    /// <inheritdoc />
    public void Map(StatusUpdateModel source, Tracker.Split.Core.Data.Entities.Status destination)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        #region Generated Mappings
        destination.Id = source.Id;
        destination.Name = source.Name;
        destination.Description = source.Description;
        destination.DisplayOrder = source.DisplayOrder;
        destination.IsActive = source.IsActive;
        destination.Created = source.Created;
        destination.CreatedBy = source.CreatedBy;
        destination.Updated = source.Updated;
        destination.UpdatedBy = source.UpdatedBy;
        destination.RowVersion = source.RowVersion;
        #endregion

        // add custom mappings below, outside the generated region, so they are kept on regeneration
        // e.g. destination.Id = source.Id;
    }

    /// <inheritdoc />
    public IQueryable<Tracker.Split.Core.Data.Entities.Status> ProjectTo(IQueryable<StatusUpdateModel> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Select(Projection);
    }
}
