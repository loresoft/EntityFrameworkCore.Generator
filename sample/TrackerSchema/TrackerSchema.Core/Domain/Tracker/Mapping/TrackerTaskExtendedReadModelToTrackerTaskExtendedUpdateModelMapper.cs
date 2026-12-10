using Arbiter.Mapping;

namespace TrackerSchema.Core.Domain.Tracker.Mapping
{
    using TrackerSchema.Core.Domain.Tracker.Models;

    /// <summary>
    /// Maps <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerTaskExtendedReadModel" /> instances to <see cref="TrackerSchema.Core.Domain.Tracker.Models.TrackerTaskExtendedUpdateModel" /> instances.
    /// </summary>
    [GenerateMapper]
    public partial class TrackerTaskExtendedReadModelToTrackerTaskExtendedUpdateModelMapper
        : MapperProfile<TrackerTaskExtendedReadModel, TrackerTaskExtendedUpdateModel>
    {
        /// <inheritdoc />
        protected override void ConfigureMapping(MappingBuilder<TrackerTaskExtendedReadModel, TrackerTaskExtendedUpdateModel> mapping)
        {
        }
    }
}
