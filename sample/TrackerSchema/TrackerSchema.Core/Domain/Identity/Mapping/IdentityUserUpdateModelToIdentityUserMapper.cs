using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Data.Identity.Entities;
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserUpdateModel" /> instances to <see cref="TrackerSchema.Core.Data.Identity.Entities.IdentityUser" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityUserUpdateModelToIdentityUserMapper
        : MapperProfile<IdentityUserUpdateModel, IdentityUser>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityUserUpdateModel, IdentityUser> mapping)
        {
        }
    }
}
