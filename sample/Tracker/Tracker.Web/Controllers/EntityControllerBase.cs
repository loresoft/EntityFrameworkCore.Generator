using System;
using System.Threading;
using System.Threading.Tasks;

using FluentValidation;

using Microsoft.AspNetCore.Mvc;

using Tracker.Core.Data;
using Tracker.Core.Definitions;
using Tracker.Core.Domain;

namespace Tracker.Web.Controllers;

[ApiController]
[Produces("application/json")]
[Route("api/[controller]")]
public abstract class EntityControllerBase<TKey, TEntity, TReadModel, TCreateModel, TUpdateModel> : QueryControllerBase<TKey, TEntity, TReadModel>
    where TKey : IEquatable<TKey>
    where TEntity : class, IHaveIdentifier<TKey>
    where TReadModel : IHaveIdentifier<TKey>
    where TCreateModel : IHaveIdentifier<TKey>
    where TUpdateModel : IHaveIdentifier<TKey>

{
    protected EntityControllerBase(
        TrackerContext dataContext,
        IMapper<TEntity, TReadModel> readMapper,
        IMapper<TCreateModel, TEntity> createMapper,
        IMapper<TUpdateModel, TEntity> updateMapper,
        IValidator<TCreateModel> createValidator,
        IValidator<TUpdateModel> updateValidator)
        : base(dataContext, readMapper)
    {
        CreateMapper = createMapper;
        UpdateMapper = updateMapper;
        CreateValidator = createValidator;
        UpdateValidator = updateValidator;
    }

    protected IMapper<TCreateModel, TEntity> CreateMapper { get; }

    protected IMapper<TUpdateModel, TEntity> UpdateMapper { get; }

    protected IValidator<TCreateModel> CreateValidator { get; }

    protected IValidator<TUpdateModel> UpdateValidator { get; }

    [HttpPost("")]
    public virtual async Task<ActionResult<TReadModel>> Create(CancellationToken cancellationToken, TCreateModel createModel)
    {
        var readModel = await CreateModel(createModel, cancellationToken);

        return readModel;
    }

    [HttpPut("{id}")]
    public virtual async Task<ActionResult<TReadModel>> Update(CancellationToken cancellationToken, TKey id, TUpdateModel updateModel)
    {
        var readModel = await UpdateModel(id, updateModel, cancellationToken);
        if (readModel == null)
            return NotFound();

        return readModel;
    }

    [HttpDelete("{id}")]
    public virtual async Task<ActionResult<TReadModel>> Delete(CancellationToken cancellationToken, TKey id)
    {
        var readModel = await DeleteModel(id, cancellationToken);
        if (readModel == null)
            return NotFound();

        return readModel;
    }


    protected virtual async Task<TReadModel> CreateModel(TCreateModel createModel, CancellationToken cancellationToken = default(CancellationToken))
    {
        var identityName = User?.Identity?.Name;

        if (createModel is ITrackCreated trackCreated)
        {
            trackCreated.Created = DateTimeOffset.UtcNow;
            trackCreated.CreatedBy = identityName;
        }
        if (createModel is ITrackUpdated trackUpdated)
        {
            trackUpdated.Updated = DateTimeOffset.UtcNow;
            trackUpdated.UpdatedBy = identityName;
        }

        // validate model
        await CreateValidator.ValidateAndThrowAsync(createModel, cancellationToken: cancellationToken);

        // create new entity from model
        var entity = CreateMapper.Map(createModel);

        // add to data set, id should be generated
        await DataContext
            .Set<TEntity>()
            .AddAsync(entity, cancellationToken);

        // save to database
        await DataContext
            .SaveChangesAsync(cancellationToken);

        // convert to read model
        var readModel = await ReadModel(entity.Id, cancellationToken);

        return readModel;
    }

    protected virtual async Task<TReadModel> UpdateModel(TKey id, TUpdateModel updateModel, CancellationToken cancellationToken = default(CancellationToken))
    {

        if (updateModel is ITrackUpdated trackUpdated)
        {
            var identityName = User?.Identity?.Name;

            trackUpdated.Updated = DateTimeOffset.UtcNow;
            trackUpdated.UpdatedBy = identityName;
        }

        // validate model
        await UpdateValidator.ValidateAndThrowAsync(updateModel, cancellationToken: cancellationToken);

        // primary key
        var keyValue = new object[] { id };

        // find entity to update by id, not model id
        var entity = await DataContext
            .Set<TEntity>()
            .FindAsync(keyValue, cancellationToken);

        if (entity == null)
            return default(TReadModel);

        // copy updates from model to entity
        UpdateMapper.Map(updateModel, entity);

        // save updates
        await DataContext
            .SaveChangesAsync(cancellationToken);

        // return read model
        var readModel = await ReadModel(id, cancellationToken);
        return readModel;
    }

    protected virtual async Task<TReadModel> DeleteModel(TKey id, CancellationToken cancellationToken = default(CancellationToken))
    {
        var dbSet = DataContext
            .Set<TEntity>();

        var keyValue = new object[] { id };

        // find entity to delete by id
        var entity = await dbSet
            .FindAsync(keyValue, cancellationToken);

        if (entity == null)
            return default(TReadModel);

        // return read model
        var readModel = await ReadModel(id, cancellationToken);

        // delete entry
        dbSet.Remove(entity);

        // save
        await DataContext
            .SaveChangesAsync(cancellationToken);

        return readModel;
    }
}
