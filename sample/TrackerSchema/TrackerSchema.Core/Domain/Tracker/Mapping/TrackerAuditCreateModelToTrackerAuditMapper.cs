using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Data.Tracker.Entities;
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerAuditCreateModel" /> instances to <see cref="TrackerSchema.Core.Data.Tracker.Entities.TrackerAudit" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerAuditCreateModelToTrackerAuditMapper
        : MapperProfile<TrackerAuditCreateModel, TrackerAudit>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerAuditCreateModel, TrackerAudit> mapping)
        {
        }
    }
}
