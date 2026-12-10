using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Data.Tracker.Entities;
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Data.Tracker.Entities.TrackerStatus" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerStatusUpdateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerStatusToTrackerStatusUpdateModelMapper
        : MapperProfile<TrackerStatus, TrackerStatusUpdateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerStatus, TrackerStatusUpdateModel> mapping)
        {
        }
    }
}
