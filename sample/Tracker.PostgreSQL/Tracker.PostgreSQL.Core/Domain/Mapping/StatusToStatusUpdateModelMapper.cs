using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class StatusToStatusUpdateModelMapper
        : MapperProfile<Status, StatusUpdateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<Status, StatusUpdateModel> mapping)
        {
        }
    }
}
