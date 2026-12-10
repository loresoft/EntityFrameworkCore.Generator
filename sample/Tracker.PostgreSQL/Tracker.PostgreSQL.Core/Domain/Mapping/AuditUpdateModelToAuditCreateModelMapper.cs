using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class AuditUpdateModelToAuditCreateModelMapper
        : MapperProfile<AuditUpdateModel, AuditCreateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<AuditUpdateModel, AuditCreateModel> mapping)
        {
        }
    }
}
