using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public struct Filter<T> where T : struct, Enum
{
    [SerializeField] private bool _use;
    [SerializeField] private T _value;

    public bool Matches(T? actual)
    {
        if (!_use)
        {
            return true;
        }

        if (!actual.HasValue)
        {
            return false;
        }

        return EqualityComparer<T>.Default.Equals(_value, actual.Value);
    }
}