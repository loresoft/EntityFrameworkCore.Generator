using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class UserLoginUpdateModelToUserLoginCreateModelMapper
        : MapperProfile<UserLoginUpdateModel, UserLoginCreateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<UserLoginUpdateModel, UserLoginCreateModel> mapping)
        {
        }
    }
}
