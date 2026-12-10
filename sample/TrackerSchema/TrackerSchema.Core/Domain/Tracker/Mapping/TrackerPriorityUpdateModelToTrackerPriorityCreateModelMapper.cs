using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerPriorityUpdateModel" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerPriorityCreateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerPriorityUpdateModelToTrackerPriorityCreateModelMapper
        : MapperProfile<TrackerPriorityUpdateModel, TrackerPriorityCreateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerPriorityUpdateModel, TrackerPriorityCreateModel> mapping)
        {
        }
    }
}
