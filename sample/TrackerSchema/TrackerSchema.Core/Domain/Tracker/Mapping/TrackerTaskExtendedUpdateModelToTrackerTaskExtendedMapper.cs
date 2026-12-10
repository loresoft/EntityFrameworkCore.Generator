using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Data.Tracker.Entities;
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerTaskExtendedUpdateModel" /> instances to <see cref="TrackerSchema.Core.Data.Tracker.Entities.TrackerTaskExtended" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerTaskExtendedUpdateModelToTrackerTaskExtendedMapper
        : MapperProfile<TrackerTaskExtendedUpdateModel, TrackerTaskExtended>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerTaskExtendedUpdateModel, TrackerTaskExtended> mapping)
        {
        }
    }
}
