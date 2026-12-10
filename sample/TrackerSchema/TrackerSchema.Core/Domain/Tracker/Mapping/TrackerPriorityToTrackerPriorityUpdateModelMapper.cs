using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Data.Tracker.Entities;
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Data.Tracker.Entities.TrackerPriority" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerPriorityUpdateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerPriorityToTrackerPriorityUpdateModelMapper
        : MapperProfile<TrackerPriority, TrackerPriorityUpdateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerPriority, TrackerPriorityUpdateModel> mapping)
        {
        }
    }
}
