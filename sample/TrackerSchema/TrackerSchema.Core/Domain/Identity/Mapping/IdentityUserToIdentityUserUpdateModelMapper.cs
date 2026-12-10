using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Data.Identity.Entities;
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Data.Identity.Entities.IdentityUser" /> instances to <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserUpdateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityUserToIdentityUserUpdateModelMapper
        : MapperProfile<IdentityUser, IdentityUserUpdateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityUser, IdentityUserUpdateModel> mapping)
        {
        }
    }
}
