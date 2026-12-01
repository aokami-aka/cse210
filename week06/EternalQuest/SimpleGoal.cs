class SimpleGoal : Goal
{
    private bool _isComplete;

    public SimpleGoal(
        string name,
        string description,
        int points,
        bool isComplete = false)
        : base(name, description, points)
    {
        _isComplete = isComplete;
    }

    public override int GetPointsForNextEvent()
    {
        return _isComplete ? 0 : Points;
    }

    public override void RecordEvent()
    {
        if (!_isComplete)
        {
            _isComplete = true;
        }
    }

    public override bool IsComplete()
    {
        return _isComplete;
    }

    public override string GetDetailsString()
    {
        string status = _isComplete ? "[X]" : "[ ]";

        return $"{status} {ShortName} ({Description}) - {Points} points";
    }

    public override string GetStringRepresentation()
    {
    return $"SimpleGoal:{ShortName}, {Description}, {Points}, {_isComplete}";
    }
}
