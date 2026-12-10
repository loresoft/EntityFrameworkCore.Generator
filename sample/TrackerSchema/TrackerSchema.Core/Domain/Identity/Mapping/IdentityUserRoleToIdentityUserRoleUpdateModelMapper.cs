using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Data.Identity.Entities;
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Data.Identity.Entities.IdentityUserRole" /> instances to <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserRoleUpdateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityUserRoleToIdentityUserRoleUpdateModelMapper
        : MapperProfile<IdentityUserRole, IdentityUserRoleUpdateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityUserRole, IdentityUserRoleUpdateModel> mapping)
        {
        }
    }
}
