using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Data.Identity.Entities;
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityRoleUpdateModel" /> instances to <see cref="TrackerSchema.Core.Data.Identity.Entities.IdentityRole" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityRoleUpdateModelToIdentityRoleMapper
        : MapperProfile<IdentityRoleUpdateModel, IdentityRole>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityRoleUpdateModel, IdentityRole> mapping)
        {
        }
    }
}
