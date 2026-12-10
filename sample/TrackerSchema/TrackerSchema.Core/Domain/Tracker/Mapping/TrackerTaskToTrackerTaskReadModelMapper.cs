using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Data.Tracker.Entities;
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Data.Tracker.Entities.TrackerTask" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerTaskReadModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerTaskToTrackerTaskReadModelMapper
        : MapperProfile<TrackerTask, TrackerTaskReadModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerTask, TrackerTaskReadModel> mapping)
        {
        }
    }
}
