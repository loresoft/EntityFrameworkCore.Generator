using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class UserReadModelToUserCreateModelMapper
        : MapperProfile<UserReadModel, UserCreateModel>
    {
        protected override void ConfigureMapping(MappingBuilder<UserReadModel, UserCreateModel> mapping)
        {
        }
    }
}
