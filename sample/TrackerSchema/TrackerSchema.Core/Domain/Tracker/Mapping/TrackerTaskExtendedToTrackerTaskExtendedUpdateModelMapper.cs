using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Data.Tracker.Entities;
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Data.Tracker.Entities.TrackerTaskExtended" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerTaskExtendedUpdateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerTaskExtendedToTrackerTaskExtendedUpdateModelMapper
        : MapperProfile<TrackerTaskExtended, TrackerTaskExtendedUpdateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerTaskExtended, TrackerTaskExtendedUpdateModel> mapping)
        {
        }
    }
}
