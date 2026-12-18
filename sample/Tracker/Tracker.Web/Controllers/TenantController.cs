using System;

using FluentValidation;

using Tracker.Core.Data;
using Tracker.Core.Domain;
using Tracker.Core.Domain.Models;

namespace Tracker.Web.Controllers;

public class TenantController : EntityControllerBase<Guid, Core.Data.Entities.Tenant, TenantReadModel, TenantCreateModel, TenantUpdateModel>
{
    public TenantController(
        TrackerContext dataContext,
        IMapper<Core.Data.Entities.Tenant, TenantReadModel> readMapper,
        IMapper<TenantCreateModel, Core.Data.Entities.Tenant> createMapper,
        IMapper<TenantUpdateModel, Core.Data.Entities.Tenant> updateMapper,
        IValidator<TenantCreateModel> createValidator,
        IValidator<TenantUpdateModel> updateValidator)
        : base(dataContext, readMapper, createMapper, updateMapper, createValidator, updateValidator)
    {
    }
}
