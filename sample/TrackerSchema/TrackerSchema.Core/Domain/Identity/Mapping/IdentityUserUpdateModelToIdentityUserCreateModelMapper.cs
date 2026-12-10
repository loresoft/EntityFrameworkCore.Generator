using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserUpdateModel" /> instances to <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserCreateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityUserUpdateModelToIdentityUserCreateModelMapper
        : MapperProfile<IdentityUserUpdateModel, IdentityUserCreateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityUserUpdateModel, IdentityUserCreateModel> mapping)
        {
        }
    }
}
