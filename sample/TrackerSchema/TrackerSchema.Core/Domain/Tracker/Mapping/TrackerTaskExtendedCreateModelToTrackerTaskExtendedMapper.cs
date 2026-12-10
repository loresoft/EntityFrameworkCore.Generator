using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Data.Tracker.Entities;
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerTaskExtendedCreateModel" /> instances to <see cref="TrackerSchema.Core.Data.Tracker.Entities.TrackerTaskExtended" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerTaskExtendedCreateModelToTrackerTaskExtendedMapper
        : MapperProfile<TrackerTaskExtendedCreateModel, TrackerTaskExtended>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerTaskExtendedCreateModel, TrackerTaskExtended> mapping)
        {
        }
    }
}
