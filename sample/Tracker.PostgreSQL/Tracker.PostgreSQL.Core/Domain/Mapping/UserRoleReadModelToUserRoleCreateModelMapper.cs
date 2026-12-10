using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class UserRoleReadModelToUserRoleCreateModelMapper
        : MapperProfile<UserRoleReadModel, UserRoleCreateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<UserRoleReadModel, UserRoleCreateModel> mapping)
        {
        }
    }
}
