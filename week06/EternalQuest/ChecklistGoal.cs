class ChecklistGoal : Goal
{
    private int _amountCompleted;
    private int _target;
    private int _bonus;

    public ChecklistGoal(
        string name,
        string description,
        int points,
        int target,
        int bonus,
        int amountCompleted = 0)
        : base(name, description, points)
    {
        _amountCompleted = amountCompleted;
        _target = target;
        _bonus = bonus;
    }

    public override int GetPointsForNextEvent()
    {
        if (IsComplete())
        {
            return 0;
        }

        // Award the bonus when the target is reached.
        return Points +
            (_amountCompleted + 1 == _target ? _bonus : 0);
    }

    public override void RecordEvent()
    {
        if (!IsComplete())
        {
            _amountCompleted++;
        }
    }

    public override bool IsComplete()
    {
        return _amountCompleted >= _target;
    }

    public override string GetDetailsString()
    {
        string status = IsComplete() ? "[X]" : "[ ]";

        return $"{status} {ShortName} ({Description}) - " +
               $"Completed {_amountCompleted}/{_target} times; " +
               $"{Points} points each time; " +
               $"{_bonus} bonus points on completion";
    }

    public override string GetStringRepresentation()
    {   
    return $"ChecklistGoal: {ShortName}, {Description}, {Points}, " +
           $"{_bonus}, {_target}, {_amountCompleted}";
    }
}
