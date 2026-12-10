using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class StatusReadModelToStatusUpdateModelMapper
        : MapperProfile<StatusReadModel, StatusUpdateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<StatusReadModel, StatusUpdateModel> mapping)
        {
        }
    }
}
