using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;

using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Shared.Domain.Mapping;

/// <summary>
/// Maps <see cref="Tracker.Split.Shared.Domain.Models.UserRoleUpdateModel" /> instances to <see cref="Tracker.Split.Shared.Domain.Models.UserRoleCreateModel" /> instances.
/// </summary>
[RegisterSingleton]
internal sealed class UserRoleUpdateModelToUserRoleCreateModelMapper
    : IMapper<UserRoleUpdateModel, UserRoleCreateModel>
{
    /// <summary>
    /// The projection expression used by <see cref="ProjectTo"/>.
    /// </summary>
    private static readonly Expression<Func<UserRoleUpdateModel, UserRoleCreateModel>> Projection = src => new UserRoleCreateModel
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
    public UserRoleCreateModel? Map(UserRoleUpdateModel? source)
    {
        if (source is null)
            return default;

        var destination = new UserRoleCreateModel();
        Map(source, destination);

        return destination;
    }

    /// <inheritdoc />
    public void Map(UserRoleUpdateModel source, UserRoleCreateModel destination)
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
    public IQueryable<UserRoleCreateModel> ProjectTo(IQueryable<UserRoleUpdateModel> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Select(Projection);
    }
}
