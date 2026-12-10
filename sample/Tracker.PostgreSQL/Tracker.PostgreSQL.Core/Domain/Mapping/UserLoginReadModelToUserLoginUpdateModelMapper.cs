using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class UserLoginReadModelToUserLoginUpdateModelMapper
        : MapperProfile<UserLoginReadModel, UserLoginUpdateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<UserLoginReadModel, UserLoginUpdateModel> mapping)
        {
        }
    }
}
