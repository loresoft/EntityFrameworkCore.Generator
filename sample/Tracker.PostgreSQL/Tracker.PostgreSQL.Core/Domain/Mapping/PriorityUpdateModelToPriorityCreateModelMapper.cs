using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class PriorityUpdateModelToPriorityCreateModelMapper
        : MapperProfile<PriorityUpdateModel, PriorityCreateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<PriorityUpdateModel, PriorityCreateModel> mapping)
        {
        }
    }
}
