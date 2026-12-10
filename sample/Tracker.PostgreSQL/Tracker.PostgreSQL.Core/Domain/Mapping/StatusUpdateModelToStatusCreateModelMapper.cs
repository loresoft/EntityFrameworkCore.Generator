using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class StatusUpdateModelToStatusCreateModelMapper
        : MapperProfile<StatusUpdateModel, StatusCreateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<StatusUpdateModel, StatusCreateModel> mapping)
        {
        }
    }
}
