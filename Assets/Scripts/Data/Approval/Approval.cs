using System;
using UnityEngine;

public class Approval
{
    private readonly ApprovalSettings _settings;
    private readonly int[] _points;

    public Approval(ApprovalSettings settings)
    {
        _settings = settings;
        _points = new int[Enum.GetValues(typeof(Professor)).Length];
        Reset();
    }

    public int GetPoints(Professor professor)
    {
        return _points[(int)professor];
    }

    public void AddPoints(Professor professor, int amount)
    {
        int index = (int)professor;
        _points[index] = Mathf.Clamp(_points[index] + amount, _settings.MinPoints, _settings.MaxPoints);
    }

    public bool IsApproved(Professor professor)
    {
        return GetPoints(professor) >= _settings.GetThreshold(professor);
    }

    public int ApprovedCount()
    {
        int count = 0;
        foreach (Professor professor in Enum.GetValues(typeof(Professor)))
        {
            if (IsApproved(professor))
            {
                count++;
            }
        }
        return count;
    }

    public int RequiredCount()
    {
        return Mathf.CeilToInt(_points.Length * _settings.RequiredFraction);
    }

    public bool HasWon()
    {
        return ApprovedCount() >= RequiredCount();
    }

    public void Reset()
    {
        for (int i = 0; i < _points.Length; i++)
        {
            _points[i] = _settings.StartPoints;
        }
    }
}