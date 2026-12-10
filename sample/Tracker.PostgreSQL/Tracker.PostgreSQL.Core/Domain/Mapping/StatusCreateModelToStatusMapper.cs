using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class StatusCreateModelToStatusMapper
        : MapperProfile<StatusCreateModel, Status>
    {
        protected override void ConfigureMapping(MappingBuilder<StatusCreateModel, Status> mapping)
        {
        }
    }
}
