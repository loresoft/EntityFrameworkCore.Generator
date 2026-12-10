using System;
using System.Collections.Generic;

namespace Tracker.Split.Shared.Domain.Models;

/// <summary>
/// Represents a create model for the <c>User</c> entity mapped to the <c>User</c> table.
/// </summary>
public class UserCreateModel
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
    /// Gets or sets the <c>EmailAddress</c> value mapped from the <c>EmailAddress</c> column.
    /// </summary>
    /// <value>
    /// The <c>EmailAddress</c> model value.
    /// </value>
    public string EmailAddress { get; set; } = null!;

    /// <summary>
    /// Gets or sets the <c>IsEmailAddressConfirmed</c> value mapped from the <c>IsEmailAddressConfirmed</c> column.
    /// </summary>
    /// <value>
    /// The <c>IsEmailAddressConfirmed</c> model value.
    /// </value>
    public bool IsEmailAddressConfirmed { get; set; }

    /// <summary>
    /// Gets or sets the <c>DisplayName</c> value mapped from the <c>DisplayName</c> column.
    /// </summary>
    /// <value>
    /// The <c>DisplayName</c> model value.
    /// </value>
    public string DisplayName { get; set; } = null!;

    /// <summary>
    /// Gets or sets the <c>AccessFailedCount</c> value mapped from the <c>AccessFailedCount</c> column.
    /// </summary>
    /// <value>
    /// The <c>AccessFailedCount</c> model value.
    /// </value>
    public int AccessFailedCount { get; set; }

    /// <summary>
    /// Gets or sets the <c>LockoutEnabled</c> value mapped from the <c>LockoutEnabled</c> column.
    /// </summary>
    /// <value>
    /// The <c>LockoutEnabled</c> model value.
    /// </value>
    public bool LockoutEnabled { get; set; }

    /// <summary>
    /// Gets or sets the <c>LockoutEnd</c> value mapped from the <c>LockoutEnd</c> column.
    /// </summary>
    /// <value>
    /// The <c>LockoutEnd</c> model value.
    /// </value>
    public DateTimeOffset? LockoutEnd { get; set; }

    /// <summary>
    /// Gets or sets the <c>LastLogin</c> value mapped from the <c>LastLogin</c> column.
    /// </summary>
    /// <value>
    /// The <c>LastLogin</c> model value.
    /// </value>
    public DateTimeOffset? LastLogin { get; set; }

    /// <summary>
    /// Gets or sets the <c>IsDeleted</c> value mapped from the <c>IsDeleted</c> column.
    /// </summary>
    /// <value>
    /// The <c>IsDeleted</c> model value.
    /// </value>
    public bool IsDeleted { get; set; }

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
