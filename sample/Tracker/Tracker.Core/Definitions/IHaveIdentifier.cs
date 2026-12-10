using System;

namespace Tracker.Core.Definitions;

public interface IHaveIdentifier<TKey>
{
    TKey Id { get; set; }
}
