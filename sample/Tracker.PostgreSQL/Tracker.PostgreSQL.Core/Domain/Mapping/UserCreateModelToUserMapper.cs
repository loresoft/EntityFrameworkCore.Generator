using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class UserCreateModelToUserMapper
        : MapperProfile<UserCreateModel, User>
    {
        protected override void ConfigureMapping(MappingBuilder<UserCreateModel, User> mapping)
        {
        }
    }
}
