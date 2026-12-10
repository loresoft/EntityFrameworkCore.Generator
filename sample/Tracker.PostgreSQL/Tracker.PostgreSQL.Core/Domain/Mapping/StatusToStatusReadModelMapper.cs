using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class StatusToStatusReadModelMapper
        : MapperProfile<Status, StatusReadModel>
    {
        protected override void ConfigureMapping(MappingBuilder<Status, StatusReadModel> mapping)
        {
        }
    }
}
