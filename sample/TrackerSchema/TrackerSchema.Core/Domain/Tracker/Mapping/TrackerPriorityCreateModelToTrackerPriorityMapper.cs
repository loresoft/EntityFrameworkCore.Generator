using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Data.Tracker.Entities;
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerPriorityCreateModel" /> instances to <see cref="TrackerSchema.Core.Data.Tracker.Entities.TrackerPriority" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerPriorityCreateModelToTrackerPriorityMapper
        : MapperProfile<TrackerPriorityCreateModel, TrackerPriority>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerPriorityCreateModel, TrackerPriority> mapping)
        {
        }
    }
}
