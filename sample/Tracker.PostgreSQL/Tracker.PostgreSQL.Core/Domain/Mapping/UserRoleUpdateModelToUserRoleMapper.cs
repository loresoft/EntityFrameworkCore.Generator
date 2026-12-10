using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class UserRoleUpdateModelToUserRoleMapper
        : MapperProfile<UserRoleUpdateModel, UserRole>
    {
        protected override void ConfigureMapping(MappingBuilder<UserRoleUpdateModel, UserRole> mapping)
        {
        }
    }
}
