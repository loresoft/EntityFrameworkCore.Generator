using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class RoleToRoleUpdateModelMapper
        : MapperProfile<Role, RoleUpdateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<Role, RoleUpdateModel> mapping)
        {
        }
    }
}
