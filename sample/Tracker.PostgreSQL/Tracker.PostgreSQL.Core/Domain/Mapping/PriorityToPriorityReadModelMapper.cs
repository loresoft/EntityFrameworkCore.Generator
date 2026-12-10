using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class PriorityToPriorityReadModelMapper
        : MapperProfile<Priority, PriorityReadModel>
    {
        protected override void ConfigureMapping(MappingBuilder<Priority, PriorityReadModel> mapping)
        {
        }
    }
}
