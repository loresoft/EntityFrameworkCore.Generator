using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserLoginUpdateModel" /> instances to <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserLoginCreateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityUserLoginUpdateModelToIdentityUserLoginCreateModelMapper
        : MapperProfile<IdentityUserLoginUpdateModel, IdentityUserLoginCreateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityUserLoginUpdateModel, IdentityUserLoginCreateModel> mapping)
        {
        }
    }
}
