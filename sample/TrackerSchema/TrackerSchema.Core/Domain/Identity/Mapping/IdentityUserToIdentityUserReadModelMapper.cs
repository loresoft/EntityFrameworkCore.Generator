using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Data.Identity.Entities;
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Data.Identity.Entities.IdentityUser" /> instances to <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserReadModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityUserToIdentityUserReadModelMapper
        : MapperProfile<IdentityUser, IdentityUserReadModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityUser, IdentityUserReadModel> mapping)
        {
        }
    }
}
