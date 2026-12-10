using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Data.Tracker.Entities;
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Data.Tracker.Entities.TrackerTask" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerTaskUpdateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerTaskToTrackerTaskUpdateModelMapper
        : MapperProfile<TrackerTask, TrackerTaskUpdateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerTask, TrackerTaskUpdateModel> mapping)
        {
        }
    }
}
