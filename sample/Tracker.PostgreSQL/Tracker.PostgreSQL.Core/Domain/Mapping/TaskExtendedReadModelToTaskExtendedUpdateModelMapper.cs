using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class TaskExtendedReadModelToTaskExtendedUpdateModelMapper
        : MapperProfile<TaskExtendedReadModel, TaskExtendedUpdateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<TaskExtendedReadModel, TaskExtendedUpdateModel> mapping)
        {
        }
    }
}
