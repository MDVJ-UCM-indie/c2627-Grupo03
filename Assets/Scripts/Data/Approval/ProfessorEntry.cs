
using System;
using UnityEngine;

[Serializable]
public class ProfessorEntry
{
    [SerializeField] private Professor _professor;
    [SerializeField] private int _threshold = 60;

    public Professor Professor { get { return _professor; } }
    public int Threshold { get { return _threshold; } }
}