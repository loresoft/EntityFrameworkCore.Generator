using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class RoleUpdateModelToRoleMapper
        : MapperProfile<RoleUpdateModel, Role>
    {
        protected override void ConfigureMapping(MappingBuilder<RoleUpdateModel, Role> mapping)
        {
        }
    }
}
