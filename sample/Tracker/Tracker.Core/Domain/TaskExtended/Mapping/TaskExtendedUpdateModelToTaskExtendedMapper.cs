using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;

using Tracker.Core.Domain.Models;

namespace Tracker.Core.Domain.Mapping;

/// <summary>
/// Maps <see cref="Tracker.Core.Domain.Models.TaskExtendedUpdateModel" /> instances to <see cref="Tracker.Core.Data.Entities.TaskExtended" /> instances.
/// </summary>
[RegisterSingleton]
internal sealed class TaskExtendedUpdateModelToTaskExtendedMapper
    : IMapper<TaskExtendedUpdateModel, Tracker.Core.Data.Entities.TaskExtended>
{
    /// <summary>
    /// The projection expression used by <see cref="ProjectTo"/>.
    /// </summary>
    private static readonly Expression<Func<TaskExtendedUpdateModel, Tracker.Core.Data.Entities.TaskExtended>> Projection = src => new Tracker.Core.Data.Entities.TaskExtended
    {
        #region Generated Projections
        TaskId = src.TaskId,
        UserAgent = src.UserAgent,
        Browser = src.Browser,
        OperatingSystem = src.OperatingSystem,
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
    public Tracker.Core.Data.Entities.TaskExtended? Map(TaskExtendedUpdateModel? source)
    {
        if (source is null)
            return default;

        var destination = new Tracker.Core.Data.Entities.TaskExtended();
        Map(source, destination);

        return destination;
    }

    /// <inheritdoc />
    public void Map(TaskExtendedUpdateModel source, Tracker.Core.Data.Entities.TaskExtended destination)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        #region Generated Mappings
        destination.TaskId = source.TaskId;
        destination.UserAgent = source.UserAgent;
        destination.Browser = source.Browser;
        destination.OperatingSystem = source.OperatingSystem;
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
    public IQueryable<Tracker.Core.Data.Entities.TaskExtended> ProjectTo(IQueryable<TaskExtendedUpdateModel> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Select(Projection);
    }
}
