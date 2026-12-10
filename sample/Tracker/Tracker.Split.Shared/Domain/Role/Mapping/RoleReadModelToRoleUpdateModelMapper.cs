using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;

using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Shared.Domain.Mapping;

/// <summary>
/// Maps <see cref="Tracker.Split.Shared.Domain.Models.RoleReadModel" /> instances to <see cref="Tracker.Split.Shared.Domain.Models.RoleUpdateModel" /> instances.
/// </summary>
[RegisterSingleton]
internal sealed class RoleReadModelToRoleUpdateModelMapper
    : IMapper<RoleReadModel, RoleUpdateModel>
{
    /// <summary>
    /// The projection expression used by <see cref="ProjectTo"/>.
    /// </summary>
    private static readonly Expression<Func<RoleReadModel, RoleUpdateModel>> Projection = src => new RoleUpdateModel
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
        // e.g. Id = src.Id,
    };

    /// <inheritdoc />
    [return: NotNullIfNotNull(nameof(source))]
    public RoleUpdateModel? Map(RoleReadModel? source)
    {
        if (source is null)
            return default;

        var destination = new RoleUpdateModel();
        Map(source, destination);

        return destination;
    }

    /// <inheritdoc />
    public void Map(RoleReadModel source, RoleUpdateModel destination)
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
        // e.g. destination.Id = source.Id;
    }

    /// <inheritdoc />
    public IQueryable<RoleUpdateModel> ProjectTo(IQueryable<RoleReadModel> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Select(Projection);
    }
}
