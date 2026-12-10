using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Data.Tracker.Entities;
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Data.Tracker.Entities.TrackerStatus" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerStatusReadModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerStatusToTrackerStatusReadModelMapper
        : MapperProfile<TrackerStatus, TrackerStatusReadModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerStatus, TrackerStatusReadModel> mapping)
        {
        }
    }
}
