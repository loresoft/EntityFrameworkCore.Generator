using System;
using System.Collections.Generic;

namespace Tracker.Split.Shared.Domain.Models;

/// <summary>
/// Represents a create model for the <c>Priority</c> entity mapped to the <c>Priority</c> table.
/// </summary>
public class PriorityCreateModel
    : IHaveIdentifier<Guid>, ITrackCreated, ITrackUpdated
{
    #region Generated Properties
    /// <summary>
    /// Gets or sets the <c>Id</c> value mapped from the <c>Id</c> column.
    /// </summary>
    /// <value>
    /// The <c>Id</c> model value.
    /// </value>
    public Guid Id { get; set; }

    /// <summary>
    /// Gets or sets the <c>Name</c> value mapped from the <c>Name</c> column.
    /// </summary>
    /// <value>
    /// The <c>Name</c> model value.
    /// </value>
    public string Name { get; set; } = null!;

    /// <summary>
    /// Gets or sets the <c>Description</c> value mapped from the <c>Description</c> column.
    /// </summary>
    /// <value>
    /// The <c>Description</c> model value.
    /// </value>
    public string? Description { get; set; }

    /// <summary>
    /// Gets or sets the <c>DisplayOrder</c> value mapped from the <c>DisplayOrder</c> column.
    /// </summary>
    /// <value>
    /// The <c>DisplayOrder</c> model value.
    /// </value>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Gets or sets the <c>IsActive</c> value mapped from the <c>IsActive</c> column.
    /// </summary>
    /// <value>
    /// The <c>IsActive</c> model value.
    /// </value>
    public bool IsActive { get; set; }

    /// <summary>
    /// Gets or sets the <c>Created</c> value mapped from the <c>Created</c> column.
    /// </summary>
    /// <value>
    /// The <c>Created</c> model value.
    /// </value>
    public DateTimeOffset Created { get; set; }

    /// <summary>
    /// Gets or sets the <c>CreatedBy</c> value mapped from the <c>CreatedBy</c> column.
    /// </summary>
    /// <value>
    /// The <c>CreatedBy</c> model value.
    /// </value>
    public string? CreatedBy { get; set; }

    /// <summary>
    /// Gets or sets the <c>Updated</c> value mapped from the <c>Updated</c> column.
    /// </summary>
    /// <value>
    /// The <c>Updated</c> model value.
    /// </value>
    public DateTimeOffset Updated { get; set; }

    /// <summary>
    /// Gets or sets the <c>UpdatedBy</c> value mapped from the <c>UpdatedBy</c> column.
    /// </summary>
    /// <value>
    /// The <c>UpdatedBy</c> model value.
    /// </value>
    public string? UpdatedBy { get; set; }

    /// <summary>
    /// Gets or sets the <c>RowVersion</c> value mapped from the <c>RowVersion</c> column.
    /// </summary>
    /// <value>
    /// The <c>RowVersion</c> model value.
    /// </value>
    public long RowVersion { get; set; }

    #endregion

}
