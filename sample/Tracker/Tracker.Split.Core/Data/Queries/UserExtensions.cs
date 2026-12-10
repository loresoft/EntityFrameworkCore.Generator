using System;
using System.Linq;
using System.Threading;

using Microsoft.EntityFrameworkCore;

namespace Tracker.Split.Core.Data.Queries;

/// <summary>
/// Provides query extension methods for <see cref="Tracker.Split.Core.Data.Entities.User" /> entities mapped to the <c>dbo.User</c> table.
/// </summary>
public static class UserExtensions
{
    #region Generated Extensions
    /// <summary>
    /// Gets the <see cref="Tracker.Split.Core.Data.Entities.User" /> entity matching the unique index <c>UX_User_EmailAddress</c>.
    /// </summary>
    /// <param name="queryable">The source query for <see cref="Tracker.Split.Core.Data.Entities.User" /> entities.</param>
    /// <param name="emailAddress">The value to match against <see cref="Tracker.Split.Core.Data.Entities.User.EmailAddress" /> mapped to the <c>EmailAddress</c> column.</param>
    /// <returns>The matching <see cref="Tracker.Split.Core.Data.Entities.User" /> entity, or <see langword="null" /> if no match is found.</returns>
    public static Tracker.Split.Core.Data.Entities.User? GetByEmailAddress(this IQueryable<Tracker.Split.Core.Data.Entities.User> queryable, string emailAddress)
    {
        if (queryable is null)
            throw new ArgumentNullException(nameof(queryable));

        return queryable.FirstOrDefault(q => q.EmailAddress == emailAddress);
    }

    /// <summary>
    /// Gets the <see cref="Tracker.Split.Core.Data.Entities.User" /> entity matching the unique index <c>UX_User_EmailAddress</c>.
    /// </summary>
    /// <param name="queryable">The source query for <see cref="Tracker.Split.Core.Data.Entities.User" /> entities.</param>
    /// <param name="emailAddress">The value to match against <see cref="Tracker.Split.Core.Data.Entities.User.EmailAddress" /> mapped to the <c>EmailAddress</c> column.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken" /> to observe while waiting for the operation to complete.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the matching <see cref="Tracker.Split.Core.Data.Entities.User" /> entity, or <see langword="null" /> if no match is found.</returns>
    public static async System.Threading.Tasks.Task<Tracker.Split.Core.Data.Entities.User?> GetByEmailAddressAsync(this IQueryable<Tracker.Split.Core.Data.Entities.User> queryable, string emailAddress, CancellationToken cancellationToken = default)
    {
        if (queryable is null)
            throw new ArgumentNullException(nameof(queryable));

        return await queryable.FirstOrDefaultAsync(q => q.EmailAddress == emailAddress, cancellationToken);
    }

    /// <summary>
    /// Gets the <see cref="Tracker.Split.Core.Data.Entities.User" /> entity matching the primary key.
    /// </summary>
    /// <param name="queryable">The source query for <see cref="Tracker.Split.Core.Data.Entities.User" /> entities.</param>
    /// <param name="id">The value to match against <see cref="Tracker.Split.Core.Data.Entities.User.Id" /> mapped to the <c>Id</c> column.</param>
    /// <returns>The matching <see cref="Tracker.Split.Core.Data.Entities.User" /> entity, or <see langword="null" /> if no match is found.</returns>
    public static Tracker.Split.Core.Data.Entities.User? GetByKey(this IQueryable<Tracker.Split.Core.Data.Entities.User> queryable, Guid id)
    {
        if (queryable is null)
            throw new ArgumentNullException(nameof(queryable));

        if (queryable is DbSet<Tracker.Split.Core.Data.Entities.User> dbSet)
            return dbSet.Find(id);

        return queryable.FirstOrDefault(q => q.Id == id);
    }

    /// <summary>
    /// Gets the <see cref="Tracker.Split.Core.Data.Entities.User" /> entity matching the primary key.
    /// </summary>
    /// <param name="queryable">The source query for <see cref="Tracker.Split.Core.Data.Entities.User" /> entities.</param>
    /// <param name="id">The value to match against <see cref="Tracker.Split.Core.Data.Entities.User.Id" /> mapped to the <c>Id</c> column.</param>
    /// <param name="cancellationToken">A <see cref="CancellationToken" /> to observe while waiting for the operation to complete.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the matching <see cref="Tracker.Split.Core.Data.Entities.User" /> entity, or <see langword="null" /> if no match is found.</returns>
    public static async System.Threading.Tasks.ValueTask<Tracker.Split.Core.Data.Entities.User?> GetByKeyAsync(this IQueryable<Tracker.Split.Core.Data.Entities.User> queryable, Guid id, CancellationToken cancellationToken = default)
    {
        if (queryable is null)
            throw new ArgumentNullException(nameof(queryable));

        if (queryable is DbSet<Tracker.Split.Core.Data.Entities.User> dbSet)
            return await dbSet.FindAsync(new object[] { id }, cancellationToken);

        return await queryable.FirstOrDefaultAsync(q => q.Id == id, cancellationToken);
    }

    #endregion

}
