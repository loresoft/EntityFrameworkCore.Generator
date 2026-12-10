using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityRoleReadModel" /> instances to <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityRoleUpdateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityRoleReadModelToIdentityRoleUpdateModelMapper
        : MapperProfile<IdentityRoleReadModel, IdentityRoleUpdateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityRoleReadModel, IdentityRoleUpdateModel> mapping)
        {
        }
    }
}
