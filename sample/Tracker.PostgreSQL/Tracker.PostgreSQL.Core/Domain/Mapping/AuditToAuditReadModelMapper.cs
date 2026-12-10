using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class AuditToAuditReadModelMapper
        : MapperProfile<Audit, AuditReadModel>
    {
        protected override void ConfigureMapping(MappingBuilder<Audit, AuditReadModel> mapping)
        {
        }
    }
}
