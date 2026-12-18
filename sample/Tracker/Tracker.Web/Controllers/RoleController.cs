using System;

using FluentValidation;

using Tracker.Core.Data;
using Tracker.Core.Domain;
using Tracker.Core.Domain.Models;

namespace Tracker.Web.Controllers;

public class RoleController : EntityControllerBase<Guid, Core.Data.Entities.Role, RoleReadModel, RoleCreateModel, RoleUpdateModel>
{
    public RoleController(
        TrackerContext dataContext,
        IMapper<Core.Data.Entities.Role, RoleReadModel> readMapper,
        IMapper<RoleCreateModel, Core.Data.Entities.Role> createMapper,
        IMapper<RoleUpdateModel, Core.Data.Entities.Role> updateMapper,
        IValidator<RoleCreateModel> createValidator,
        IValidator<RoleUpdateModel> updateValidator)
        : base(dataContext, readMapper, createMapper, updateMapper, createValidator, updateValidator)
    {
    }
}
