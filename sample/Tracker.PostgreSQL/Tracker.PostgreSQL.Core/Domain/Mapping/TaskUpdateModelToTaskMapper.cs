using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class TaskUpdateModelToTaskMapper
        : MapperProfile<TaskUpdateModel, Task>
    {
        protected override void ConfigureMapping(MappingBuilder<TaskUpdateModel, Task> mapping)
        {
        }
    }
}
