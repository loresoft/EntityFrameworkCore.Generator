using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class RoleUpdateModelToRoleCreateModelMapper
        : MapperProfile<RoleUpdateModel, RoleCreateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<RoleUpdateModel, RoleCreateModel> mapping)
        {
        }
    }
}
