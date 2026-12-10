using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;

using Tracker.Split.Shared.Domain;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Core.Domain.Mapping;

/// <summary>
/// Maps <see cref="Tracker.Split.Shared.Domain.Models.UserRoleCreateModel" /> instances to <see cref="Tracker.Split.Core.Data.Entities.UserRole" /> instances.
/// </summary>
[RegisterSingleton]
internal sealed class UserRoleCreateModelToUserRoleMapper
    : IMapper<UserRoleCreateModel, Tracker.Split.Core.Data.Entities.UserRole>
{
    /// <summary>
    /// The projection expression used by <see cref="ProjectTo"/>.
    /// </summary>
    private static readonly Expression<Func<UserRoleCreateModel, Tracker.Split.Core.Data.Entities.UserRole>> Projection = src => new Tracker.Split.Core.Data.Entities.UserRole
    {
        #region Generated Projections
        UserId = src.UserId,
        RoleId = src.RoleId,
        #endregion

        // add custom projections below, outside the generated region, so they are kept on regeneration
        // keep them in sync with Map, and use only expressions the database provider can translate
        // e.g. Id = src.Id,
    };

    /// <inheritdoc />
    [return: NotNullIfNotNull(nameof(source))]
    public Tracker.Split.Core.Data.Entities.UserRole? Map(UserRoleCreateModel? source)
    {
        if (source is null)
            return default;

        var destination = new Tracker.Split.Core.Data.Entities.UserRole();
        Map(source, destination);

        return destination;
    }

    /// <inheritdoc />
    public void Map(UserRoleCreateModel source, Tracker.Split.Core.Data.Entities.UserRole destination)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        #region Generated Mappings
        destination.UserId = source.UserId;
        destination.RoleId = source.RoleId;
        #endregion

        // add custom mappings below, outside the generated region, so they are kept on regeneration
        // e.g. destination.Id = source.Id;
    }

    /// <inheritdoc />
    public IQueryable<Tracker.Split.Core.Data.Entities.UserRole> ProjectTo(IQueryable<UserRoleCreateModel> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Select(Projection);
    }
}
