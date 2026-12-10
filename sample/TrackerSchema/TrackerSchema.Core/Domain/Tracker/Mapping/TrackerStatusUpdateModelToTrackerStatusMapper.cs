using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Data.Tracker.Entities;
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerStatusUpdateModel" /> instances to <see cref="TrackerSchema.Core.Data.Tracker.Entities.TrackerStatus" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerStatusUpdateModelToTrackerStatusMapper
        : MapperProfile<TrackerStatusUpdateModel, TrackerStatus>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerStatusUpdateModel, TrackerStatus> mapping)
        {
        }
    }
}
