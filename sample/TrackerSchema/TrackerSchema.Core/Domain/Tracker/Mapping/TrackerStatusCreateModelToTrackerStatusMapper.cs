using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Data.Tracker.Entities;
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerStatusCreateModel" /> instances to <see cref="TrackerSchema.Core.Data.Tracker.Entities.TrackerStatus" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerStatusCreateModelToTrackerStatusMapper
        : MapperProfile<TrackerStatusCreateModel, TrackerStatus>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerStatusCreateModel, TrackerStatus> mapping)
        {
        }
    }
}
