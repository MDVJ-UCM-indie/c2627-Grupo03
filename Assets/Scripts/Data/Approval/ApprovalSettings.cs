using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ApprovalSettings", menuName = "Game/Approval Settings")]
public class ApprovalSettings : ScriptableObject
{
    [SerializeField] private int _startPoints = 50;
    [SerializeField] private int _minPoints = 0;
    [SerializeField] private int _maxPoints = 100;
    [SerializeField] private int _defaultThreshold = 60;
    [SerializeField, Range(0f, 1f)] private float _requiredFraction = 0.75f;
    [SerializeField] private List<ProfessorEntry> _professors = new();

    public int StartPoints { get { return _startPoints; } }
    public int MinPoints { get { return _minPoints; } }
    public int MaxPoints { get { return _maxPoints; } }
    public float RequiredFraction { get { return _requiredFraction; } }

    public int GetThreshold(Professor professor)
    {
        for (int i = 0; i < _professors.Count; i++)
        {
            if (_professors[i].Professor == professor)
            {
                return _professors[i].Threshold;
            }
        }
        return _defaultThreshold;
    }
}