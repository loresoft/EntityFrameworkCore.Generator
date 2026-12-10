using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class PriorityReadModelToPriorityCreateModelMapper
        : MapperProfile<PriorityReadModel, PriorityCreateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<PriorityReadModel, PriorityCreateModel> mapping)
        {
        }
    }
}
