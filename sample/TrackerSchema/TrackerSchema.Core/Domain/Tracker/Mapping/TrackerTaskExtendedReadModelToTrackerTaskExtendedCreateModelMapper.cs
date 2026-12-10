using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerTaskExtendedReadModel" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerTaskExtendedCreateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerTaskExtendedReadModelToTrackerTaskExtendedCreateModelMapper
        : MapperProfile<TrackerTaskExtendedReadModel, TrackerTaskExtendedCreateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerTaskExtendedReadModel, TrackerTaskExtendedCreateModel> mapping)
        {
        }
    }
}
