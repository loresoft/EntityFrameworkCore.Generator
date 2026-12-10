using System;

namespace Tracker.Split.Shared.Definitions;

public interface ITrackUpdated
{
    DateTimeOffset Updated { get; set; }
    string? UpdatedBy { get; set; }
}
