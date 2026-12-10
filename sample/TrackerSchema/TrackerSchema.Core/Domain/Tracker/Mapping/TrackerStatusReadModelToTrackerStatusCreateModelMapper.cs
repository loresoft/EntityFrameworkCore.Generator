using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerStatusReadModel" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerStatusCreateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerStatusReadModelToTrackerStatusCreateModelMapper
        : MapperProfile<TrackerStatusReadModel, TrackerStatusCreateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerStatusReadModel, TrackerStatusCreateModel> mapping)
        {
        }
    }
}
