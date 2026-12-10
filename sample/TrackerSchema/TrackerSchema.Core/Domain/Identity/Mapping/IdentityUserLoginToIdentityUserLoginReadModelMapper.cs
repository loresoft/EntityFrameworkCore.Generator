using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Data.Identity.Entities;
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Data.Identity.Entities.IdentityUserLogin" /> instances to <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserLoginReadModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityUserLoginToIdentityUserLoginReadModelMapper
        : MapperProfile<IdentityUserLogin, IdentityUserLoginReadModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityUserLogin, IdentityUserLoginReadModel> mapping)
        {
        }
    }
}
