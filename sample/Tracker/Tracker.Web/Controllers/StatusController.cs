using Tracker.Core.Data;
using Tracker.Core.Domain;
using Tracker.Core.Domain.Models;

namespace Tracker.Web.Controllers;

public class StatusController : QueryControllerBase<int, Core.Data.Entities.Status, StatusReadModel>
{
    public StatusController(TrackerContext dataContext, IMapper<Core.Data.Entities.Status, StatusReadModel> readMapper)
        : base(dataContext, readMapper)
    {
    }
}
