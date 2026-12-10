using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserLoginReadModel" /> instances to <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserLoginUpdateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityUserLoginReadModelToIdentityUserLoginUpdateModelMapper
        : MapperProfile<IdentityUserLoginReadModel, IdentityUserLoginUpdateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityUserLoginReadModel, IdentityUserLoginUpdateModel> mapping)
        {
        }
    }
}
