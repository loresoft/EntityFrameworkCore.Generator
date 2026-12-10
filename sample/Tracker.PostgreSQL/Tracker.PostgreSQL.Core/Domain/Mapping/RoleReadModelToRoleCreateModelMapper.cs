using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class RoleReadModelToRoleCreateModelMapper
        : MapperProfile<RoleReadModel, RoleCreateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<RoleReadModel, RoleCreateModel> mapping)
        {
        }
    }
}
