using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;

using Tracker.Split.Shared.Domain;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Core.Domain.Mapping;

/// <summary>
/// Maps <see cref="Tracker.Split.Core.Data.Entities.Audit" /> instances to <see cref="Tracker.Split.Shared.Domain.Models.AuditUpdateModel" /> instances.
/// </summary>
[RegisterSingleton]
internal sealed class AuditToAuditUpdateModelMapper
    : IMapper<Tracker.Split.Core.Data.Entities.Audit, AuditUpdateModel>
{
    /// <summary>
    /// The projection expression used by <see cref="ProjectTo"/>.
    /// </summary>
    private static readonly Expression<Func<Tracker.Split.Core.Data.Entities.Audit, AuditUpdateModel>> Projection = src => new AuditUpdateModel
    {
        #region Generated Projections
        Id = src.Id,
        Date = src.Date,
        UserId = src.UserId,
        TaskId = src.TaskId,
        Content = src.Content,
        Username = src.Username,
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
    public AuditUpdateModel? Map(Tracker.Split.Core.Data.Entities.Audit? source)
    {
        if (source is null)
            return default;

        var destination = new AuditUpdateModel();
        Map(source, destination);

        return destination;
    }

    /// <inheritdoc />
    public void Map(Tracker.Split.Core.Data.Entities.Audit source, AuditUpdateModel destination)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        #region Generated Mappings
        destination.Id = source.Id;
        destination.Date = source.Date;
        destination.UserId = source.UserId;
        destination.TaskId = source.TaskId;
        destination.Content = source.Content;
        destination.Username = source.Username;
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
    public IQueryable<AuditUpdateModel> ProjectTo(IQueryable<Tracker.Split.Core.Data.Entities.Audit> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Select(Projection);
    }
}
