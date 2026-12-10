using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class UserLoginReadModelToUserLoginCreateModelMapper
        : MapperProfile<UserLoginReadModel, UserLoginCreateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<UserLoginReadModel, UserLoginCreateModel> mapping)
        {
        }
    }
}
