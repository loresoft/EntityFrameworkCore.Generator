using System;

namespace Tracker.Split.Shared.Definitions;

public interface ITrackDeleted
{
    bool IsDeleted { get; set; }
}