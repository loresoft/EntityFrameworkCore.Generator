using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserRoleReadModel" /> instances to <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserRoleUpdateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityUserRoleReadModelToIdentityUserRoleUpdateModelMapper
        : MapperProfile<IdentityUserRoleReadModel, IdentityUserRoleUpdateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityUserRoleReadModel, IdentityUserRoleUpdateModel> mapping)
        {
        }
    }
}
