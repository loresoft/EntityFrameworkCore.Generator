using System;

namespace Tracker.Split.Shared.Definitions;

public interface IHaveIdentifier<TKey>
{
    TKey Id { get; set; }
}
