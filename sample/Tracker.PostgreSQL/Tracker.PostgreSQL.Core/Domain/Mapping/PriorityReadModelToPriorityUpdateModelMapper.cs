using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class PriorityReadModelToPriorityUpdateModelMapper
        : MapperProfile<PriorityReadModel, PriorityUpdateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<PriorityReadModel, PriorityUpdateModel> mapping)
        {
        }
    }
}
