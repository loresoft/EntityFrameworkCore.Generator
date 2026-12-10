using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class TaskExtendedReadModelToTaskExtendedCreateModelMapper
        : MapperProfile<TaskExtendedReadModel, TaskExtendedCreateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<TaskExtendedReadModel, TaskExtendedCreateModel> mapping)
        {
        }
    }
}
