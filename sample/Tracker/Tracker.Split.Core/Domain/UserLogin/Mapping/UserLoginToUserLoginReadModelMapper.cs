using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;

using Tracker.Split.Shared.Domain;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Core.Domain.Mapping;

/// <summary>
/// Maps <see cref="Tracker.Split.Core.Data.Entities.UserLogin" /> instances to <see cref="Tracker.Split.Shared.Domain.Models.UserLoginReadModel" /> instances.
/// </summary>
[RegisterSingleton]
internal sealed class UserLoginToUserLoginReadModelMapper
    : IMapper<Tracker.Split.Core.Data.Entities.UserLogin, UserLoginReadModel>
{
    /// <summary>
    /// The projection expression used by <see cref="ProjectTo"/>.
    /// </summary>
    private static readonly Expression<Func<Tracker.Split.Core.Data.Entities.UserLogin, UserLoginReadModel>> Projection = src => new UserLoginReadModel
    {
        #region Generated Projections
        Id = src.Id,
        EmailAddress = src.EmailAddress,
        UserId = src.UserId,
        UserAgent = src.UserAgent,
        Browser = src.Browser,
        OperatingSystem = src.OperatingSystem,
        DeviceFamily = src.DeviceFamily,
        DeviceBrand = src.DeviceBrand,
        DeviceModel = src.DeviceModel,
        IpAddress = src.IpAddress,
        IsSuccessful = src.IsSuccessful,
        FailureMessage = src.FailureMessage,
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
    public UserLoginReadModel? Map(Tracker.Split.Core.Data.Entities.UserLogin? source)
    {
        if (source is null)
            return default;

        var destination = new UserLoginReadModel();
        Map(source, destination);

        return destination;
    }

    /// <inheritdoc />
    public void Map(Tracker.Split.Core.Data.Entities.UserLogin source, UserLoginReadModel destination)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        #region Generated Mappings
        destination.Id = source.Id;
        destination.EmailAddress = source.EmailAddress;
        destination.UserId = source.UserId;
        destination.UserAgent = source.UserAgent;
        destination.Browser = source.Browser;
        destination.OperatingSystem = source.OperatingSystem;
        destination.DeviceFamily = source.DeviceFamily;
        destination.DeviceBrand = source.DeviceBrand;
        destination.DeviceModel = source.DeviceModel;
        destination.IpAddress = source.IpAddress;
        destination.IsSuccessful = source.IsSuccessful;
        destination.FailureMessage = source.FailureMessage;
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
    public IQueryable<UserLoginReadModel> ProjectTo(IQueryable<Tracker.Split.Core.Data.Entities.UserLogin> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Select(Projection);
    }
}
