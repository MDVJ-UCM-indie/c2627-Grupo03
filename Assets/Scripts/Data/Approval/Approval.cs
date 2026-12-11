
using System;
public class Approval
{
    private readonly int[] values = new int[Enum.GetValues(typeof(Professor)).Length];

    public void Add(Professor professor, int amount)
    {
        values[(int)professor] += amount;
    }

    public void AddFrom(Approval other)
    {
        for (int i = 0; i < values.Length; i++)
        {
            values[i] += other.values[i];
        }
    }

    public int Get(Professor professor)
    {
        return values[(int)professor];
    }

    public void Reset()
    {
        Array.Clear(values, 0, values.Length);
    }
}