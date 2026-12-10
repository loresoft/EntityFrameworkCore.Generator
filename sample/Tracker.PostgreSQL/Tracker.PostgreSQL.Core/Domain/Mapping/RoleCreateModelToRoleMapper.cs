using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class RoleCreateModelToRoleMapper
        : MapperProfile<RoleCreateModel, Role>
    {
        protected override void ConfigureMapping(MappingBuilder<RoleCreateModel, Role> mapping)
        {
        }
    }
}
