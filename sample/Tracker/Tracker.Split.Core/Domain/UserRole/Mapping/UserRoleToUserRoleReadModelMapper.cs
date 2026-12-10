using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;

using Tracker.Split.Shared.Domain;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Core.Domain.Mapping;

/// <summary>
/// Maps <see cref="Tracker.Split.Core.Data.Entities.UserRole" /> instances to <see cref="Tracker.Split.Shared.Domain.Models.UserRoleReadModel" /> instances.
/// </summary>
[RegisterSingleton]
internal sealed class UserRoleToUserRoleReadModelMapper
    : IMapper<Tracker.Split.Core.Data.Entities.UserRole, UserRoleReadModel>
{
    /// <summary>
    /// The projection expression used by <see cref="ProjectTo"/>.
    /// </summary>
    private static readonly Expression<Func<Tracker.Split.Core.Data.Entities.UserRole, UserRoleReadModel>> Projection = src => new UserRoleReadModel
    {
        #region Generated Projections
        UserId = src.UserId,
        RoleId = src.RoleId,
        #endregion

        // add custom projections below, outside the generated region, so they are kept on regeneration
        // keep them in sync with Map, and use only expressions the database provider can translate
        // e.g. denormalize a related entity, translated to a join so no Include is needed
        // PriorityName = src.Priority.Name,
    };

    /// <inheritdoc />
    [return: NotNullIfNotNull(nameof(source))]
    public UserRoleReadModel? Map(Tracker.Split.Core.Data.Entities.UserRole? source)
    {
        if (source is null)
            return default;

        var destination = new UserRoleReadModel();
        Map(source, destination);

        return destination;
    }

    /// <inheritdoc />
    public void Map(Tracker.Split.Core.Data.Entities.UserRole source, UserRoleReadModel destination)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        #region Generated Mappings
        destination.UserId = source.UserId;
        destination.RoleId = source.RoleId;
        #endregion

        // add custom mappings below, outside the generated region, so they are kept on regeneration
        // e.g. denormalize a related entity, the navigation property must be loaded with Include
        // destination.PriorityName = source.Priority?.Name;
    }

    /// <inheritdoc />
    public IQueryable<UserRoleReadModel> ProjectTo(IQueryable<Tracker.Split.Core.Data.Entities.UserRole> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Select(Projection);
    }
}
