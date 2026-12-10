using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class UserUpdateModelToUserMapper
        : MapperProfile<UserUpdateModel, User>
    {
        protected override void ConfigureMapping(MappingBuilder<UserUpdateModel, User> mapping)
        {
        }
    }
}
