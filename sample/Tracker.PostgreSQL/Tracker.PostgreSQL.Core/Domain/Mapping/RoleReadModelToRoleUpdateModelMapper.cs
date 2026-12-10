using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class RoleReadModelToRoleUpdateModelMapper
        : MapperProfile<RoleReadModel, RoleUpdateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<RoleReadModel, RoleUpdateModel> mapping)
        {
        }
    }
}
