using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class AuditReadModelToAuditCreateModelMapper
        : MapperProfile<AuditReadModel, AuditCreateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<AuditReadModel, AuditCreateModel> mapping)
        {
        }
    }
}
