using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class AuditCreateModelToAuditMapper
        : MapperProfile<AuditCreateModel, Audit>
    {
        protected override void ConfigureMapping(MappingBuilder<AuditCreateModel, Audit> mapping)
        {
        }
    }
}
