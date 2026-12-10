using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class PriorityUpdateModelToPriorityMapper
        : MapperProfile<PriorityUpdateModel, Priority>
    {
        protected override void ConfigureMapping(MappingBuilder<PriorityUpdateModel, Priority> mapping)
        {
        }
    }
}
