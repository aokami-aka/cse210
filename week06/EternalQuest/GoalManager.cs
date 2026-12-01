using System;
using System.Collections.Generic;
using System.IO;

class GoalManager
{
    private List<Goal> _goals;
    private int _score;

    public GoalManager()
    {
        _goals = new List<Goal>();
        _score = 0;
    }

    public void Start()
    {
        bool running = true;

        while (running)
        {
            Console.WriteLine("\n========== ETERNAL QUEST ==========");
            DisplayPlayerInfo();

            Console.WriteLine("\n1. Create New Goal");
            Console.WriteLine("2. Record Goal Event");
            Console.WriteLine("3. Display Goals");
            Console.WriteLine("4. Save Goals");
            Console.WriteLine("5. Load Goals");
            Console.WriteLine("0. Quit");
            Console.Write("Select an option: ");

            string choice = Console.ReadLine() ?? "";

            switch (choice)
            {
                case "1": CreateGoal(); break;
                case "2": RecordEvent(); break;
                case "3": DisplayGoals(); break;
                case "4": SaveGoals(); break;
                case "5": LoadGoals(); break;
                case "0": running = false; break;
                default:
                    Console.WriteLine("Invalid option. Please try again.");
                    break;
            }
        }

        Console.WriteLine("\nThank you for playing Eternal Quest!");
    }

    private void DisplayPlayerInfo()
    {
        int level = (_score / 500) + 1;
        string title;

        if (level >= 10)
            title = "Eternal Legend";
        else if (level >= 7)
            title = "Master Adventurer";
        else if (level >= 5)
            title = "Quest Champion";
        else if (level >= 3)
            title = "Dedicated Seeker";
        else
            title = "New Adventurer";

        Console.WriteLine(
            $"Score: {_score} points | Level: {level} | Title: {title}");

        Console.WriteLine(
            $"Points until next level: {500 - (_score % 500)}");
    }

    private void CreateGoal()
    {
        Console.WriteLine("\nWhat type of goal would you like to create?");
        Console.WriteLine("1. Simple Goal");
        Console.WriteLine("2. Eternal Goal");
        Console.WriteLine("3. Checklist Goal");
        Console.Write("Choose a type: ");

        string type = Console.ReadLine() ?? "";

        Console.Write("Goal name: ");
        string name = ReadRequiredText();

        Console.Write("Goal description: ");
        string description = ReadRequiredText();

        int points = ReadInt("Points to earn for each event: ", 1);

        Goal newGoal;

        switch (type)
        {
            case "1":
                newGoal = new SimpleGoal(name, description, points);
                break;

            case "2":
                newGoal = new EternalGoal(name, description, points);
                break;

            case "3":
                int target = ReadInt(
                    "How many times must this goal be completed? ", 1);

                int bonus = ReadInt(
                    "Bonus points for completing the checklist: ", 0);

                newGoal = new ChecklistGoal(
                    name, description, points, target, bonus);
                break;

            default:
                Console.WriteLine("Invalid goal type.");
                return;
        }

        _goals.Add(newGoal);
        Console.WriteLine("Goal created successfully!");
    }

    private void RecordEvent()
    {
        if (_goals.Count == 0)
        {
            Console.WriteLine("You do not have any goals yet.");
            return;
        }

        DisplayGoals();

        int index = ReadInt(
            "Enter the number of the goal you accomplished: ",
            1, _goals.Count) - 1;

        Goal selectedGoal = _goals[index];

        if (selectedGoal.IsComplete() &&
            selectedGoal is not EternalGoal)
        {
            Console.WriteLine(
                "That goal is already complete. No points were awarded.");
            return;
        }

        int earnedPoints = selectedGoal.GetPointsForNextEvent();

        selectedGoal.RecordEvent();

        _score += earnedPoints;

        Console.WriteLine(
            $"Congratulations! You earned {earnedPoints} points.");

        Console.WriteLine($"Your new score is {_score} points.");

        DisplayPlayerInfo();
    }

    private void DisplayGoals()
    {
        Console.WriteLine("\n========== YOUR GOALS ==========");

        if (_goals.Count == 0)
        {
            Console.WriteLine("No goals have been created yet.");
            return;
        }

        for (int i = 0; i < _goals.Count; i++)
        {
            Console.WriteLine(
                $"{i + 1}. {_goals[i].GetDetailsString()}");
        }
    }

    public void SaveGoals()
    {
        Console.Write("Enter a filename to save to (for example goals.txt): ");
        string filename = ReadRequiredText();

        try
        {
            using (StreamWriter outputFile = new StreamWriter(filename))
            {
                outputFile.WriteLine(_score);

                foreach (Goal goal in _goals)
                {
                    outputFile.WriteLine(
                        goal.GetStringRepresentation());
                }
            }

            Console.WriteLine("Goals and score saved successfully.");
        }
        catch (Exception exception)
        {
            Console.WriteLine(
                $"Could not save the file: {exception.Message}");
        }
    }

    public void LoadGoals()
    {
        Console.Write("Enter the filename to load (for example goals.txt): ");
        string filename = ReadRequiredText();

        if (!File.Exists(filename))
        {
            Console.WriteLine(
                "File not found. Your current goals have not been changed.");
            return;
        }

        try
        {
            string[] lines = File.ReadAllLines(filename);

            if (lines.Length == 0 ||
                !int.TryParse(lines[0], out int loadedScore))
            {
                Console.WriteLine("The save file is invalid.");
                return;
            }

            List<Goal> loadedGoals = new List<Goal>();

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                Goal loadedGoal =
                    Goal.CreateGoalFromString(lines[i]);

                if (loadedGoal == null)
                {
                    Console.WriteLine(
                        $"A goal on line {i + 1} could not be loaded.");
                    return;
                }

                loadedGoals.Add(loadedGoal);
            }

            _score = loadedScore;
            _goals = loadedGoals;

            Console.WriteLine("Goals and score loaded successfully.");

            DisplayPlayerInfo();
        }
        catch (Exception exception)
        {
            Console.WriteLine(
                $"Could not load the file: {exception.Message}");
        }
    }

    private static string ReadRequiredText()
    {
        string value = Console.ReadLine() ?? "";

        while (string.IsNullOrWhiteSpace(value))
        {
            Console.Write("Please enter a value: ");
            value = Console.ReadLine() ?? "";
        }

        return value.Trim();
    }

    private static int ReadInt(
        string prompt, int minimum, int maximum = int.MaxValue)
    {
        Console.Write(prompt);

        while (true)
        {
            string input = Console.ReadLine() ?? "";

            if (int.TryParse(input, out int value) &&
                value >= minimum && value <= maximum)
            {
                return value;
            }

            Console.Write(
                $"Enter a whole number between {minimum} and {maximum}: ");
        }
    }
}
