using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class TaskExtendedCreateModelToTaskExtendedMapper
        : MapperProfile<TaskExtendedCreateModel, TaskExtended>
    {
        protected override void ConfigureMapping(MappingBuilder<TaskExtendedCreateModel, TaskExtended> mapping)
        {
        }
    }
}
