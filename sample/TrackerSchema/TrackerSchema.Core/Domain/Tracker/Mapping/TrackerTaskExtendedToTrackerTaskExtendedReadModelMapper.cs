using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Data.Tracker.Entities;
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Data.Tracker.Entities.TrackerTaskExtended" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerTaskExtendedReadModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerTaskExtendedToTrackerTaskExtendedReadModelMapper
        : MapperProfile<TrackerTaskExtended, TrackerTaskExtendedReadModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerTaskExtended, TrackerTaskExtendedReadModel> mapping)
        {
        }
    }
}
