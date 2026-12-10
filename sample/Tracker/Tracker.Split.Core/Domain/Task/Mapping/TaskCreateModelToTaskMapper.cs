using System;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Linq.Expressions;

using Tracker.Split.Shared.Domain;
using Tracker.Split.Shared.Domain.Models;

namespace Tracker.Split.Core.Domain.Mapping;

/// <summary>
/// Maps <see cref="Tracker.Split.Shared.Domain.Models.TaskCreateModel" /> instances to <see cref="Tracker.Split.Core.Data.Entities.Task" /> instances.
/// </summary>
[RegisterSingleton]
internal sealed class TaskCreateModelToTaskMapper
    : IMapper<TaskCreateModel, Tracker.Split.Core.Data.Entities.Task>
{
    /// <summary>
    /// The projection expression used by <see cref="ProjectTo"/>.
    /// </summary>
    private static readonly Expression<Func<TaskCreateModel, Tracker.Split.Core.Data.Entities.Task>> Projection = src => new Tracker.Split.Core.Data.Entities.Task
    {
        #region Generated Projections
        Id = src.Id,
        StatusId = src.StatusId,
        PriorityId = src.PriorityId,
        Title = src.Title,
        Description = src.Description,
        StartDate = src.StartDate,
        DueDate = src.DueDate,
        CompleteDate = src.CompleteDate,
        AssignedId = src.AssignedId,
        TenantId = src.TenantId,
        Created = src.Created,
        CreatedBy = src.CreatedBy,
        Updated = src.Updated,
        UpdatedBy = src.UpdatedBy,
        RowVersion = src.RowVersion,
        PeriodStart1 = src.PeriodStart1,
        PeriodEnd1 = src.PeriodEnd1,
        #endregion

        // add custom projections below, outside the generated region, so they are kept on regeneration
        // keep them in sync with Map, and use only expressions the database provider can translate
        // e.g. Id = src.Id,
    };

    /// <inheritdoc />
    [return: NotNullIfNotNull(nameof(source))]
    public Tracker.Split.Core.Data.Entities.Task? Map(TaskCreateModel? source)
    {
        if (source is null)
            return default;

        var destination = new Tracker.Split.Core.Data.Entities.Task();
        Map(source, destination);

        return destination;
    }

    /// <inheritdoc />
    public void Map(TaskCreateModel source, Tracker.Split.Core.Data.Entities.Task destination)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);

        #region Generated Mappings
        destination.Id = source.Id;
        destination.StatusId = source.StatusId;
        destination.PriorityId = source.PriorityId;
        destination.Title = source.Title;
        destination.Description = source.Description;
        destination.StartDate = source.StartDate;
        destination.DueDate = source.DueDate;
        destination.CompleteDate = source.CompleteDate;
        destination.AssignedId = source.AssignedId;
        destination.TenantId = source.TenantId;
        destination.Created = source.Created;
        destination.CreatedBy = source.CreatedBy;
        destination.Updated = source.Updated;
        destination.UpdatedBy = source.UpdatedBy;
        destination.RowVersion = source.RowVersion;
        destination.PeriodStart1 = source.PeriodStart1;
        destination.PeriodEnd1 = source.PeriodEnd1;
        #endregion

        // add custom mappings below, outside the generated region, so they are kept on regeneration
        // e.g. destination.Id = source.Id;
    }

    /// <inheritdoc />
    public IQueryable<Tracker.Split.Core.Data.Entities.Task> ProjectTo(IQueryable<TaskCreateModel> source)
    {
        ArgumentNullException.ThrowIfNull(source);

        return source.Select(Projection);
    }
}
