using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Data.Tracker.Entities;
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerTaskUpdateModel" /> instances to <see cref="TrackerSchema.Core.Data.Tracker.Entities.TrackerTask" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerTaskUpdateModelToTrackerTaskMapper
        : MapperProfile<TrackerTaskUpdateModel, TrackerTask>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerTaskUpdateModel, TrackerTask> mapping)
        {
        }
    }
}
