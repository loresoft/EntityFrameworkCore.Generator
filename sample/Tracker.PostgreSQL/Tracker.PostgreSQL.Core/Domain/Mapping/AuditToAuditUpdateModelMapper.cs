using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class AuditToAuditUpdateModelMapper
        : MapperProfile<Audit, AuditUpdateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<Audit, AuditUpdateModel> mapping)
        {
        }
    }
}
