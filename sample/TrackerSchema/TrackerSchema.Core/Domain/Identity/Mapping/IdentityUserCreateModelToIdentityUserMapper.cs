using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Data.Identity.Entities;
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserCreateModel" /> instances to <see cref="TrackerSchema.Core.Data.Identity.Entities.IdentityUser" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityUserCreateModelToIdentityUserMapper
        : MapperProfile<IdentityUserCreateModel, IdentityUser>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityUserCreateModel, IdentityUser> mapping)
        {
        }
    }
}
