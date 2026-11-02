using System;

public class PromptGenerator
{
    private List<string> _prompts;
    private Random _random;

    public PromptGenerator()
    {
        _random = new Random();

        _prompts = new List<string>
        {
            "What was the best part of my day?",
            "Who made me smile today?",
            "What is something new I learned today?",
            "What challenge did I overcome today?",
            "What am I grateful for today?",
            "What would I like to improve tomorrow?",
            "What moment today do I want to remember forever?",
            "How did I help someone today?"
        };
    }

    public string GetRandomPrompt()
    {
        int index = _random.Next(_prompts.Count);
        return _prompts[index];
    }
}