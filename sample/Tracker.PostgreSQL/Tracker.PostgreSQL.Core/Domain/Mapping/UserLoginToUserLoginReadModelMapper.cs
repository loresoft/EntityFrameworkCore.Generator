using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class UserLoginToUserLoginReadModelMapper
        : MapperProfile<UserLogin, UserLoginReadModel>
    {
        protected override void ConfigureMapping(MappingBuilder<UserLogin, UserLoginReadModel> mapping)
        {
        }
    }
}
