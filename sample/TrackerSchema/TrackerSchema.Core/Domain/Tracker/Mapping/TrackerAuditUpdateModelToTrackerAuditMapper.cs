using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Data.Tracker.Entities;
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerAuditUpdateModel" /> instances to <see cref="TrackerSchema.Core.Data.Tracker.Entities.TrackerAudit" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerAuditUpdateModelToTrackerAuditMapper
        : MapperProfile<TrackerAuditUpdateModel, TrackerAudit>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerAuditUpdateModel, TrackerAudit> mapping)
        {
        }
    }
}
