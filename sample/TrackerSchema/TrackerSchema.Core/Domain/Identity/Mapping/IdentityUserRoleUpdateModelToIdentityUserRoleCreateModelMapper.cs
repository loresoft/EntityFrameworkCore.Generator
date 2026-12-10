using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserRoleUpdateModel" /> instances to <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserRoleCreateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityUserRoleUpdateModelToIdentityUserRoleCreateModelMapper
        : MapperProfile<IdentityUserRoleUpdateModel, IdentityUserRoleCreateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityUserRoleUpdateModel, IdentityUserRoleCreateModel> mapping)
        {
        }
    }
}
