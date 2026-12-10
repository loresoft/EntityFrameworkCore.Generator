using Arbiter.Mapping;

namespace Tracker.PostgreSQL.Core.Domain.Mapping
{
    using Tracker.PostgreSQL.Core.Data.Entities;
    using Tracker.PostgreSQL.Core.Domain.Models;

    [GenerateMapper]
    public partial class UserToUserReadModelMapper
        : MapperProfile<User, UserReadModel>
    {
        protected override void ConfigureMapping(MappingBuilder<User, UserReadModel> mapping)
        {
        }
    }
}
