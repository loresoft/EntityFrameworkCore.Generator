using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Data.Identity.Entities;
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Data.Identity.Entities.IdentityUserLogin" /> instances to <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserLoginUpdateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityUserLoginToIdentityUserLoginUpdateModelMapper
        : MapperProfile<IdentityUserLogin, IdentityUserLoginUpdateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityUserLogin, IdentityUserLoginUpdateModel> mapping)
        {
        }
    }
}
