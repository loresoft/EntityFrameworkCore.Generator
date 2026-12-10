using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerAuditReadModel" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerAuditCreateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerAuditReadModelToTrackerAuditCreateModelMapper
        : MapperProfile<TrackerAuditReadModel, TrackerAuditCreateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerAuditReadModel, TrackerAuditCreateModel> mapping)
        {
        }
    }
}
