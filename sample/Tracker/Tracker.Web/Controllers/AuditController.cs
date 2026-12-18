using System;

using FluentValidation;

using Tracker.Core.Data;
using Tracker.Core.Domain;
using Tracker.Core.Domain.Models;

namespace Tracker.Web.Controllers;

public class AuditController : EntityControllerBase<Guid, Core.Data.Entities.Audit, AuditReadModel, AuditCreateModel, AuditUpdateModel>
{
    public AuditController(
        TrackerContext dataContext,
        IMapper<Core.Data.Entities.Audit, AuditReadModel> readMapper,
        IMapper<AuditCreateModel, Core.Data.Entities.Audit> createMapper,
        IMapper<AuditUpdateModel, Core.Data.Entities.Audit> updateMapper,
        IValidator<AuditCreateModel> createValidator,
        IValidator<AuditUpdateModel> updateValidator)
        : base(dataContext, readMapper, createMapper, updateMapper, createValidator, updateValidator)
    {
    }
}
