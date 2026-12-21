using System.Collections.Generic;

namespace SGTV3.Settings;

public class NonNullSafeDictionary<TKey, TValue> : Dictionary<TKey, TValue> where TValue : class
{
    public new TValue? this[TKey key]
    {
        get => TryGetValue(key, out var value) ? value : null;
        set => base[key] = value;
    }
}
