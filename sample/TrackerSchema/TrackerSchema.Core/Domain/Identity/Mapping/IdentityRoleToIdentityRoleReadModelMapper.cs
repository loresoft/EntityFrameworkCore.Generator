using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Data.Identity.Entities;
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Data.Identity.Entities.IdentityRole" /> instances to <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityRoleReadModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityRoleToIdentityRoleReadModelMapper
        : MapperProfile<IdentityRole, IdentityRoleReadModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityRole, IdentityRoleReadModel> mapping)
        {
        }
    }
}
