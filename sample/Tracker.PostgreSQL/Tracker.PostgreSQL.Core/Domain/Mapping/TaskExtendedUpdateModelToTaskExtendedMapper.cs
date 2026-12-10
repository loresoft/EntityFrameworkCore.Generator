using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class TaskExtendedUpdateModelToTaskExtendedMapper
        : MapperProfile<TaskExtendedUpdateModel, TaskExtended>
    {
        protected override void ConfigureMapping(MappingBuilder<TaskExtendedUpdateModel, TaskExtended> mapping)
        {
        }
    }
}
