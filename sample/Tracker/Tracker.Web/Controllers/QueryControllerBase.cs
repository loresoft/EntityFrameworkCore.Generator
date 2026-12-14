using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using Tracker.Core.Data;
using Tracker.Core.Definitions;
using Tracker.Core.Domain;

namespace Tracker.Web.Controllers;

[ApiController]
[Produces("application/json")]
[Route("api/[controller]")]
public abstract class QueryControllerBase<TEntity, TReadModel> : ControllerBase
    where TEntity : class, IHaveIdentifier<Guid>
    where TReadModel : IHaveIdentifier<Guid>
{
    protected QueryControllerBase(TrackerContext dataContext, IMapper<TEntity, TReadModel> readMapper)
    {
        DataContext = dataContext;
        ReadMapper = readMapper;
    }

    protected TrackerContext DataContext { get; }

    protected IMapper<TEntity, TReadModel> ReadMapper { get; }


    [HttpGet("{id}")]
    public virtual async Task<ActionResult<TReadModel>> Get(CancellationToken cancellationToken, Guid id)
    {
        var readModel = await ReadModel(id, cancellationToken);

        if (readModel == null)
            return NotFound();

        return readModel;
    }

    [HttpGet("")]
    public virtual async Task<ActionResult<IReadOnlyList<TReadModel>>> List(CancellationToken cancellationToken)
    {
        var listResult = await QueryModel(null, cancellationToken);

        return Ok(listResult);
    }


    protected virtual async Task<TReadModel> ReadModel(Guid id, CancellationToken cancellationToken = default(CancellationToken))
    {
        var query = DataContext
            .Set<TEntity>()
            .AsNoTracking()
            .Where(p => p.Id == id);

        var model = await ReadMapper
            .ProjectTo(query)
            .FirstOrDefaultAsync(cancellationToken);

        return model;
    }

    protected virtual async Task<IReadOnlyList<TReadModel>> QueryModel(Expression<Func<TEntity, bool>> predicate = null, CancellationToken cancellationToken = default(CancellationToken))
    {
        var dbSet = DataContext
            .Set<TEntity>();

        var query = dbSet.AsNoTracking();
        if (predicate != null)
            query = query.Where(predicate);

        var results = await ReadMapper
            .ProjectTo(query)
            .ToListAsync(cancellationToken);

        return results;
    }
}
