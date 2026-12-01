class EternalGoal : Goal
{
    public EternalGoal(
        string name,
        string description,
        int points)
        : base(name, description, points)
    {
    }

    public override int GetPointsForNextEvent()
    {
        return Points;
    }

    public override void RecordEvent()
    {
        // Eternal goals can be recorded repeatedly.
        // They are never marked as complete.
    }

    public override bool IsComplete()
    {
        return false;
    }

    public override string GetDetailsString()
    {
        return $"[∞] {ShortName} ({Description}) - {Points} points each time";
    }

    public override string GetStringRepresentation()
    {
    return $"EternalGoal: {ShortName}, {Description}, {Points}";
    }
}
