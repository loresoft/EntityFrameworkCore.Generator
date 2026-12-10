using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;

using Tracker.Split.Shared.Domain;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Core.Domain.Mapping;

/// <summary>
/// Maps <see cref="Tracker.Split.Core.Data.Entities.Role" /> instances to <see cref="Tracker.Split.Shared.Domain.Models.RoleUpdateModel" /> instances.
/// </summary>
[RegisterSingleton]
internal sealed class RoleToRoleUpdateModelMapper
    : IMapper<Tracker.Split.Core.Data.Entities.Role, RoleUpdateModel>
{
    /// <summary>
    /// The projection expression used by <see cref="ProjectTo"/>.
    /// </summary>
    private static readonly Expression<Func<Tracker.Split.Core.Data.Entities.Role, RoleUpdateModel>> Projection = src => new RoleUpdateModel
    {
        #region Generated Projections
        Id = src.Id,
        Name = src.Name,
        Description = src.Description,
        Created = src.Created,
        CreatedBy = src.CreatedBy,
        Updated = src.Updated,
        UpdatedBy = src.UpdatedBy,
        RowVersion = src.RowVersion,
        #endregion

        // add custom projections below, outside the generated region, so they are kept on regeneration
        // keep them in sync with Map, and use only expressions the database provider can translate
        // e.g. denormalize a related entity, translated to a join so no Include is needed
        // PriorityName = src.Priority.Name,
    };

    /// <inheritdoc />
    [return: NotNullIfNotNull(nameof(source))]
    public RoleUpdateModel? Map(Tracker.Split.Core.Data.Entities.Role? source)
    {
        if (source is null)
            return default;

        var destination = new RoleUpdateModel();
        Map(source, destination);

        return destination;
    }

    /// <inheritdoc />
    public void Map(Tracker.Split.Core.Data.Entities.Role source, RoleUpdateModel destination)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        #region Generated Mappings
        destination.Id = source.Id;
        destination.Name = source.Name;
        destination.Description = source.Description;
        destination.Created = source.Created;
        destination.CreatedBy = source.CreatedBy;
        destination.Updated = source.Updated;
        destination.UpdatedBy = source.UpdatedBy;
        destination.RowVersion = source.RowVersion;
        #endregion

        // add custom mappings below, outside the generated region, so they are kept on regeneration
        // e.g. denormalize a related entity, the navigation property must be loaded with Include
        // destination.PriorityName = source.Priority?.Name;
    }

    /// <inheritdoc />
    public IQueryable<RoleUpdateModel> ProjectTo(IQueryable<Tracker.Split.Core.Data.Entities.Role> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Select(Projection);
    }
}
