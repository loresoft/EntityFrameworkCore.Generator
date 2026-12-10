using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class UserRoleUpdateModelToUserRoleCreateModelMapper
        : MapperProfile<UserRoleUpdateModel, UserRoleCreateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<UserRoleUpdateModel, UserRoleCreateModel> mapping)
        {
        }
    }
}
