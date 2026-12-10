using System;

namespace Tracker.Split.Shared.Definitions;

public interface ITrackConcurrency
{
    string RowVersion { get; set; }
}