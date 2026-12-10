using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class TaskReadModelToTaskCreateModelMapper
        : MapperProfile<TaskReadModel, TaskCreateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<TaskReadModel, TaskCreateModel> mapping)
        {
        }
    }
}
