using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Data.Tracker.Entities;
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Data.Tracker.Entities.TrackerPriority" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerPriorityReadModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerPriorityToTrackerPriorityReadModelMapper
        : MapperProfile<TrackerPriority, TrackerPriorityReadModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerPriority, TrackerPriorityReadModel> mapping)
        {
        }
    }
}
