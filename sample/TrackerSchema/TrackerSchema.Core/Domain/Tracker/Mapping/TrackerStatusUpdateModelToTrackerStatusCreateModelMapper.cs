using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerStatusUpdateModel" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerStatusCreateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerStatusUpdateModelToTrackerStatusCreateModelMapper
        : MapperProfile<TrackerStatusUpdateModel, TrackerStatusCreateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerStatusUpdateModel, TrackerStatusCreateModel> mapping)
        {
        }
    }
}
