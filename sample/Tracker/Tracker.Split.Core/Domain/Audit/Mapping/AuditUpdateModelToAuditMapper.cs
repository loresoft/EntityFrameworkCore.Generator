using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;

using Tracker.Split.Shared.Domain;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Core.Domain.Mapping;

/// <summary>
/// Maps <see cref="Tracker.Split.Shared.Domain.Models.AuditUpdateModel" /> instances to <see cref="Tracker.Split.Core.Data.Entities.Audit" /> instances.
/// </summary>
[RegisterSingleton]
internal sealed class AuditUpdateModelToAuditMapper
    : IMapper<AuditUpdateModel, Tracker.Split.Core.Data.Entities.Audit>
{
    /// <summary>
    /// The projection expression used by <see cref="ProjectTo"/>.
    /// </summary>
    private static readonly Expression<Func<AuditUpdateModel, Tracker.Split.Core.Data.Entities.Audit>> Projection = src => new Tracker.Split.Core.Data.Entities.Audit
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
        // e.g. Id = src.Id,
    };

    /// <inheritdoc />
    [return: NotNullIfNotNull(nameof(source))]
    public Tracker.Split.Core.Data.Entities.Audit? Map(AuditUpdateModel? source)
    {
        if (source is null)
            return default;

        var destination = new Tracker.Split.Core.Data.Entities.Audit();
        Map(source, destination);

        return destination;
    }

    /// <inheritdoc />
    public void Map(AuditUpdateModel source, Tracker.Split.Core.Data.Entities.Audit destination)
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
        // e.g. destination.Id = source.Id;
    }

    /// <inheritdoc />
    public IQueryable<Tracker.Split.Core.Data.Entities.Audit> ProjectTo(IQueryable<AuditUpdateModel> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Select(Projection);
    }
}
