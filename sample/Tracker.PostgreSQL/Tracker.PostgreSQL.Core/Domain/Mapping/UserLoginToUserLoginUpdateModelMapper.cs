using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class UserLoginToUserLoginUpdateModelMapper
        : MapperProfile<UserLogin, UserLoginUpdateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<UserLogin, UserLoginUpdateModel> mapping)
        {
        }
    }
}
