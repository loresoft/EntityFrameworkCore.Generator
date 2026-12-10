using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class StatusReadModelToStatusCreateModelMapper
        : MapperProfile<StatusReadModel, StatusCreateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<StatusReadModel, StatusCreateModel> mapping)
        {
        }
    }
}
