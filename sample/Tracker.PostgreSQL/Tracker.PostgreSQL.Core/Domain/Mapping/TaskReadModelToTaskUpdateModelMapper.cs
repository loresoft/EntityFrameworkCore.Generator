using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class TaskReadModelToTaskUpdateModelMapper
        : MapperProfile<TaskReadModel, TaskUpdateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<TaskReadModel, TaskUpdateModel> mapping)
        {
        }
    }
}
