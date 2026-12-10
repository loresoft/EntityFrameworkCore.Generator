using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class RoleToRoleReadModelMapper
        : MapperProfile<Role, RoleReadModel>
    {
        protected override void ConfigureMapping(MappingBuilder<Role, RoleReadModel> mapping)
        {
        }
    }
}
