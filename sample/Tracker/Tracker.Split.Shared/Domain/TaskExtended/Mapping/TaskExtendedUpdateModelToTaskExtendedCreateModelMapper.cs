using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;

using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Shared.Domain.Mapping;

/// <summary>
/// Maps <see cref="Tracker.Split.Shared.Domain.Models.TaskExtendedUpdateModel" /> instances to <see cref="Tracker.Split.Shared.Domain.Models.TaskExtendedCreateModel" /> instances.
/// </summary>
[RegisterSingleton]
internal sealed class TaskExtendedUpdateModelToTaskExtendedCreateModelMapper
    : IMapper<TaskExtendedUpdateModel, TaskExtendedCreateModel>
{
    /// <summary>
    /// The projection expression used by <see cref="ProjectTo"/>.
    /// </summary>
    private static readonly Expression<Func<TaskExtendedUpdateModel, TaskExtendedCreateModel>> Projection = src => new TaskExtendedCreateModel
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
    public TaskExtendedCreateModel? Map(TaskExtendedUpdateModel? source)
    {
        if (source is null)
            return default;

        var destination = new TaskExtendedCreateModel();
        Map(source, destination);

        return destination;
    }

    /// <inheritdoc />
    public void Map(TaskExtendedUpdateModel source, TaskExtendedCreateModel destination)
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
    public IQueryable<TaskExtendedCreateModel> ProjectTo(IQueryable<TaskExtendedUpdateModel> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Select(Projection);
    }
}
