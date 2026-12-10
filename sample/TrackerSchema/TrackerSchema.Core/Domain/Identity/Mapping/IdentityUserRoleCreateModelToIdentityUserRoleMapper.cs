using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Data.Identity.Entities;
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserRoleCreateModel" /> instances to <see cref="TrackerSchema.Core.Data.Identity.Entities.IdentityUserRole" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityUserRoleCreateModelToIdentityUserRoleMapper
        : MapperProfile<IdentityUserRoleCreateModel, IdentityUserRole>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityUserRoleCreateModel, IdentityUserRole> mapping)
        {
        }
    }
}
