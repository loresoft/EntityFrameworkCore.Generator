using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Data.Identity.Entities;
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserLoginUpdateModel" /> instances to <see cref="TrackerSchema.Core.Data.Identity.Entities.IdentityUserLogin" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityUserLoginUpdateModelToIdentityUserLoginMapper
        : MapperProfile<IdentityUserLoginUpdateModel, IdentityUserLogin>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityUserLoginUpdateModel, IdentityUserLogin> mapping)
        {
        }
    }
}
