using Tracker.Core.Data;
using Tracker.Core.Domain;
using Tracker.Core.Domain.Models;

namespace Tracker.Web.Controllers;

public class PriorityController : QueryControllerBase<int, Core.Data.Entities.Priority, PriorityReadModel>
{
    public PriorityController(TrackerContext dataContext, IMapper<Core.Data.Entities.Priority, PriorityReadModel> readMapper)
        : base(dataContext, readMapper)
    {
    }
}
