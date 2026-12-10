using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class UserUpdateModelToUserCreateModelMapper
        : MapperProfile<UserUpdateModel, UserCreateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<UserUpdateModel, UserCreateModel> mapping)
        {
        }
    }
}
