using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class TaskCreateModelToTaskMapper
        : MapperProfile<TaskCreateModel, Task>
    {
        protected override void ConfigureMapping(MappingBuilder<TaskCreateModel, Task> mapping)
        {
        }
    }
}
