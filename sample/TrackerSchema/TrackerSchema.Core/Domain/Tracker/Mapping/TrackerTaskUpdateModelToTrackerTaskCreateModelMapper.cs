using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerTaskUpdateModel" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerTaskCreateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerTaskUpdateModelToTrackerTaskCreateModelMapper
        : MapperProfile<TrackerTaskUpdateModel, TrackerTaskCreateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerTaskUpdateModel, TrackerTaskCreateModel> mapping)
        {
        }
    }
}
