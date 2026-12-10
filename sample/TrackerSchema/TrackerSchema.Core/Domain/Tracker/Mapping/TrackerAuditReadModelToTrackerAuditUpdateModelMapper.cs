using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerAuditReadModel" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerAuditUpdateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerAuditReadModelToTrackerAuditUpdateModelMapper
        : MapperProfile<TrackerAuditReadModel, TrackerAuditUpdateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerAuditReadModel, TrackerAuditUpdateModel> mapping)
        {
        }
    }
}
