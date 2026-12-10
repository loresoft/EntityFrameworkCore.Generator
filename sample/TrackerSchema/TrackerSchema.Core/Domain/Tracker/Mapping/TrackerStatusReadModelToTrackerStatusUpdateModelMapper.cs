using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerStatusReadModel" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerStatusUpdateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerStatusReadModelToTrackerStatusUpdateModelMapper
        : MapperProfile<TrackerStatusReadModel, TrackerStatusUpdateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerStatusReadModel, TrackerStatusUpdateModel> mapping)
        {
        }
    }
}
