using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Data.Tracker.Entities;
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Data.Tracker.Entities.TrackerAudit" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerAuditUpdateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerAuditToTrackerAuditUpdateModelMapper
        : MapperProfile<TrackerAudit, TrackerAuditUpdateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerAudit, TrackerAuditUpdateModel> mapping)
        {
        }
    }
}
