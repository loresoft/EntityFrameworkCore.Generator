using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class UserRoleReadModelToUserRoleUpdateModelMapper
        : MapperProfile<UserRoleReadModel, UserRoleUpdateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<UserRoleReadModel, UserRoleUpdateModel> mapping)
        {
        }
    }
}
