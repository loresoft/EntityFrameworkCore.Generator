using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class StatusUpdateModelToStatusMapper
        : MapperProfile<StatusUpdateModel, Status>
    {
        protected override void ConfigureMapping(MappingBuilder<StatusUpdateModel, Status> mapping)
        {
        }
    }
}
