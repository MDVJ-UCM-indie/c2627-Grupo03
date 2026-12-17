using UnityEngine;
using System.Collections.Generic;

public class TextPoolSelector
{
    private readonly Dictionary<TextPool, int> _lastUsedIndexes = new();

    public string SelectRandomText(TextPool pool)
    {
        if (pool == null || pool.Texts == null || pool.Texts.Count == 0)
        {
            Debug.LogWarning("Cannot select random text from a null or empty TextPool.");
            return string.Empty;
        }

        int count = pool.Texts.Count;

        int selectedIndex;

        if (count == 1)
        {
            selectedIndex = 0;
        }
        else
        {
            _lastUsedIndexes.TryGetValue(pool, out int lastUsedIndex);

            selectedIndex = Random.Range(0, count - 1);

            if (_lastUsedIndexes.ContainsKey(pool) && selectedIndex >= lastUsedIndex)
            {
                selectedIndex++;
            }
        }

        _lastUsedIndexes[pool] = selectedIndex;

        return pool.Texts[selectedIndex].Text;
    }
}
