using System;

using FluentValidation;

using Tracker.Core.Data;
using Tracker.Core.Domain;
using Tracker.Core.Domain.Models;

namespace Tracker.Web.Controllers;

public class UserController : EntityControllerBase<Guid, Core.Data.Entities.User, UserReadModel, UserCreateModel, UserUpdateModel>
{
    public UserController(
        TrackerContext dataContext,
        IMapper<Core.Data.Entities.User, UserReadModel> readMapper,
        IMapper<UserCreateModel, Core.Data.Entities.User> createMapper,
        IMapper<UserUpdateModel, Core.Data.Entities.User> updateMapper,
        IValidator<UserCreateModel> createValidator,
        IValidator<UserUpdateModel> updateValidator)
        : base(dataContext, readMapper, createMapper, updateMapper, createValidator, updateValidator)
    {
    }
}
