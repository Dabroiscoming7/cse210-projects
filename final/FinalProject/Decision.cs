using System.Collections.Generic;

abstract class Decision
{
    protected List<Choice> _choices;

    public Decision()
    {
        _choices = new List<Choice>();
    }

    public abstract List<Choice> GetAvailableChoices(PlayerState state);

    public void AddChoice(Choice choice)
    {
        _choices.Add(choice);
    }
}

class StandardDecision : Decision
{
    public override List<Choice> GetAvailableChoices(PlayerState state)
    {
        List<Choice> available = new List<Choice>();
        foreach (Choice choice in _choices)
        {
            if (choice.IsAvailable(state))
            {
                available.Add(choice);
            }
        }
        return available;
    }
}

class ConditionalDecision : Decision
{
    public override List<Choice> GetAvailableChoices(PlayerState state)
    {
        List<Choice> available = new List<Choice>();
        foreach (Choice choice in _choices)
        {
            if (choice.IsAvailable(state))
            {
                available.Add(choice);
            }
        }
        return available;
    }
}