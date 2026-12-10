using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Identity.Mapping
{
    using TrackerSchema.Core.Domain.Identity.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityRoleReadModel" /> instances to <see cref="TrackerSchema.Core.Domain.Identity.Models.IdentityRoleCreateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class IdentityRoleReadModelToIdentityRoleCreateModelMapper
        : MapperProfile<IdentityRoleReadModel, IdentityRoleCreateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<IdentityRoleReadModel, IdentityRoleCreateModel> mapping)
        {
        }
    }
}
