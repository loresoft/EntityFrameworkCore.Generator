using System;

using FluentValidation;

using Tracker.Core.Data;
using Tracker.Core.Domain;
using Tracker.Core.Domain.Models;

namespace Tracker.Web.Controllers;

public class TaskController : EntityControllerBase<Guid, Core.Data.Entities.Task, TaskReadModel, TaskCreateModel, TaskUpdateModel>
{
    public TaskController(
        TrackerContext dataContext,
        IMapper<Core.Data.Entities.Task, TaskReadModel> readMapper,
        IMapper<TaskCreateModel, Core.Data.Entities.Task> createMapper,
        IMapper<TaskUpdateModel, Core.Data.Entities.Task> updateMapper,
        IValidator<TaskCreateModel> createValidator,
        IValidator<TaskUpdateModel> updateValidator)
        : base(dataContext, readMapper, createMapper, updateMapper, createValidator, updateValidator)
    {
    }
}
