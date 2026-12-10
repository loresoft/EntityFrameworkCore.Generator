using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class UserLoginUpdateModelToUserLoginMapper
        : MapperProfile<UserLoginUpdateModel, UserLogin>
    {
        protected override void ConfigureMapping(MappingBuilder<UserLoginUpdateModel, UserLogin> mapping)
        {
        }
    }
}
