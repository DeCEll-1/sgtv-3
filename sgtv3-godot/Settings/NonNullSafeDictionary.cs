using System.Collections.Generic;

namespace SGTV3.Settings;

public class NonNullSafeDictionary<TKey, TValue> : Dictionary<TKey, TValue> where TValue : class where TKey : notnull
{
    public new TValue? this[TKey key]
    {
        get => TryGetValue(key, out var value) ? value : null;
        set
        {
            if (value is null)
            {
                this.Remove(key);
                return;
            }

            base[key] = value;
        }
    }
}
