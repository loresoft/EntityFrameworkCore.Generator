using System;
using System.Collections.Generic;

namespace Tracker.Core.Domain.Models;

/// <summary>
/// Represents a update model for the <c>Tenant</c> entity mapped to the <c>Tenant</c> table.
/// </summary>
public partial class TenantUpdateModel
    : EntityUpdateModel<Guid>
{
    #region Generated Properties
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
    /// Gets or sets the <c>IsActive</c> value mapped from the <c>IsActive</c> column.
    /// </summary>
    /// <value>
    /// The <c>IsActive</c> model value.
    /// </value>
    public bool IsActive { get; set; }

    #endregion

}
