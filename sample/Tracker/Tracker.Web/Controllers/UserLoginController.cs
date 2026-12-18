using System;

using Tracker.Core.Data;
using Tracker.Core.Domain;
using Tracker.Core.Domain.Models;

namespace Tracker.Web.Controllers;

public class UserLoginController : QueryControllerBase<Guid, Core.Data.Entities.UserLogin, UserLoginReadModel>
{
    public UserLoginController(TrackerContext dataContext, IMapper<Core.Data.Entities.UserLogin, UserLoginReadModel> readMapper)
        : base(dataContext, readMapper)
    {
    }
}
