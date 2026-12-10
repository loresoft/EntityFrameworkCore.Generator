using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class TaskExtendedUpdateModelToTaskExtendedCreateModelMapper
        : MapperProfile<TaskExtendedUpdateModel, TaskExtendedCreateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<TaskExtendedUpdateModel, TaskExtendedCreateModel> mapping)
        {
        }
    }
}
