using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class UserRoleToUserRoleUpdateModelMapper
        : MapperProfile<UserRole, UserRoleUpdateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<UserRole, UserRoleUpdateModel> mapping)
        {
        }
    }
}
