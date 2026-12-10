using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class UserReadModelToUserUpdateModelMapper
        : MapperProfile<UserReadModel, UserUpdateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<UserReadModel, UserUpdateModel> mapping)
        {
        }
    }
}
