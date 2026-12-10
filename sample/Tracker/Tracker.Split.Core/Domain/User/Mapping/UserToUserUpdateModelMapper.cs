using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;

using Tracker.Split.Shared.Domain;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Core.Domain.Mapping;

/// <summary>
/// Maps <see cref="Tracker.Split.Core.Data.Entities.User" /> instances to <see cref="Tracker.Split.Shared.Domain.Models.UserUpdateModel" /> instances.
/// </summary>
[RegisterSingleton]
internal sealed class UserToUserUpdateModelMapper
    : IMapper<Tracker.Split.Core.Data.Entities.User, UserUpdateModel>
{
    /// <summary>
    /// The projection expression used by <see cref="ProjectTo"/>.
    /// </summary>
    private static readonly Expression<Func<Tracker.Split.Core.Data.Entities.User, UserUpdateModel>> Projection = src => new UserUpdateModel
    {
        #region Generated Projections
        Id = src.Id,
        EmailAddress = src.EmailAddress,
        IsEmailAddressConfirmed = src.IsEmailAddressConfirmed,
        DisplayName = src.DisplayName,
        AccessFailedCount = src.AccessFailedCount,
        LockoutEnabled = src.LockoutEnabled,
        LockoutEnd = src.LockoutEnd,
        LastLogin = src.LastLogin,
        IsDeleted = src.IsDeleted,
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
    public UserUpdateModel? Map(Tracker.Split.Core.Data.Entities.User? source)
    {
        if (source is null)
            return default;

        var destination = new UserUpdateModel();
        Map(source, destination);

        return destination;
    }

    /// <inheritdoc />
    public void Map(Tracker.Split.Core.Data.Entities.User source, UserUpdateModel destination)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        #region Generated Mappings
        destination.Id = source.Id;
        destination.EmailAddress = source.EmailAddress;
        destination.IsEmailAddressConfirmed = source.IsEmailAddressConfirmed;
        destination.DisplayName = source.DisplayName;
        destination.AccessFailedCount = source.AccessFailedCount;
        destination.LockoutEnabled = source.LockoutEnabled;
        destination.LockoutEnd = source.LockoutEnd;
        destination.LastLogin = source.LastLogin;
        destination.IsDeleted = source.IsDeleted;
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
    public IQueryable<UserUpdateModel> ProjectTo(IQueryable<Tracker.Split.Core.Data.Entities.User> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Select(Projection);
    }
}
