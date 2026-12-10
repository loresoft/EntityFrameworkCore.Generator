using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerPriorityReadModel" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerPriorityCreateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerPriorityReadModelToTrackerPriorityCreateModelMapper
        : MapperProfile<TrackerPriorityReadModel, TrackerPriorityCreateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerPriorityReadModel, TrackerPriorityCreateModel> mapping)
        {
        }
    }
}
