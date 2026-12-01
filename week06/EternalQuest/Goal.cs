abstract class Goal
{
    private string _shortName;
    private string _description;
    private int _points;

    protected string ShortName => _shortName;
    protected string Description => _description;
    protected int Points => _points;

    public Goal(string name, string description, int points)
    {
        _shortName = name;
        _description = description;
        _points = points;
    }

    public string GetShortName()
    {
        return _shortName;
    }

    public int GetPoints()
    {
        return _points;
    }

    public abstract int GetPointsForNextEvent();
    public abstract void RecordEvent();
    public abstract bool IsComplete();
    public abstract string GetDetailsString();
    public abstract string GetStringRepresentation();

    public static Goal CreateGoalFromString(string line)
    {
        try
        {
            string[] typeAndDetails = line.Split(':', 2);

            if (typeAndDetails.Length != 2)
                return null;

            string type = typeAndDetails[0].Trim();
            string[] parts = typeAndDetails[1].Split(',');

            string name = parts[0].Trim();
            string description = parts[1].Trim();
            int points = int.Parse(parts[2].Trim());

            switch (type)
            {
                case "SimpleGoal":
                    return new SimpleGoal(
                        name, description, points,
                        bool.Parse(parts[3].Trim()));

                case "EternalGoal":
                    return new EternalGoal(
                        name, description, points);

                case "ChecklistGoal":
                    int bonus = int.Parse(parts[3].Trim());
                    int target = int.Parse(parts[4].Trim());
                    int amountCompleted = int.Parse(parts[5].Trim());

                    return new ChecklistGoal(
                        name, description, points,
                        target, bonus, amountCompleted);

                default:
                    return null;
            }
        }
        catch
        {
            return null;
        }
    }
}
