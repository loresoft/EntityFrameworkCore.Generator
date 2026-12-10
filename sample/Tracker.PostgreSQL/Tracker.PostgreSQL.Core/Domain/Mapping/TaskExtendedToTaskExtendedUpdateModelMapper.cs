using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class TaskExtendedToTaskExtendedUpdateModelMapper
        : MapperProfile<TaskExtended, TaskExtendedUpdateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<TaskExtended, TaskExtendedUpdateModel> mapping)
        {
        }
    }
}
