using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerAuditUpdateModel" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerAuditCreateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerAuditUpdateModelToTrackerAuditCreateModelMapper
        : MapperProfile<TrackerAuditUpdateModel, TrackerAuditCreateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerAuditUpdateModel, TrackerAuditCreateModel> mapping)
        {
        }
    }
}
