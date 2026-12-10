using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerTaskReadModel" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerTaskCreateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerTaskReadModelToTrackerTaskCreateModelMapper
        : MapperProfile<TrackerTaskReadModel, TrackerTaskCreateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerTaskReadModel, TrackerTaskCreateModel> mapping)
        {
        }
    }
}
