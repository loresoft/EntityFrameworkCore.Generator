using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class TaskExtendedToTaskExtendedReadModelMapper
        : MapperProfile<TaskExtended, TaskExtendedReadModel>
    {
        protected override void ConfigureMapping(MappingBuilder<TaskExtended, TaskExtendedReadModel> mapping)
        {
        }
    }
}
