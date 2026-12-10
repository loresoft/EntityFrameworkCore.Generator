using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class AuditReadModelToAuditUpdateModelMapper
        : MapperProfile<AuditReadModel, AuditUpdateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<AuditReadModel, AuditUpdateModel> mapping)
        {
        }
    }
}
