using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class TaskUpdateModelToTaskCreateModelMapper
        : MapperProfile<TaskUpdateModel, TaskCreateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<TaskUpdateModel, TaskCreateModel> mapping)
        {
        }
    }
}
