using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Data.Tracker.Entities;
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Data.Tracker.Entities.TrackerAudit" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerAuditReadModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerAuditToTrackerAuditReadModelMapper
        : MapperProfile<TrackerAudit, TrackerAuditReadModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerAudit, TrackerAuditReadModel> mapping)
        {
        }
    }
}
