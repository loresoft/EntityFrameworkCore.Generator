using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Data.Identity.Entities;
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserLoginCreateModel" /> instances to <see cref="TrackerSchema.Core.Data.Identity.Entities.IdentityUserLogin" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityUserLoginCreateModelToIdentityUserLoginMapper
        : MapperProfile<IdentityUserLoginCreateModel, IdentityUserLogin>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityUserLoginCreateModel, IdentityUserLogin> mapping)
        {
        }
    }
}
