using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserRoleReadModel" /> instances to <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityUserRoleCreateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityUserRoleReadModelToIdentityUserRoleCreateModelMapper
        : MapperProfile<IdentityUserRoleReadModel, IdentityUserRoleCreateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityUserRoleReadModel, IdentityUserRoleCreateModel> mapping)
        {
        }
    }
}
