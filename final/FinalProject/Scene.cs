using System;

abstract class StoryNode
{
    protected string _id;
    protected string _text;

    public StoryNode(string id, string text)
    {
        _id = id;
        _text = text;
    }

    public string GetId()
    {
        return _id;
    }

    public void Display()
    {
        Console.WriteLine(_text);
    }
}

class Scene : StoryNode
{
    private Decision _decision;

    public Scene(string id, string text, Decision decision)
        : base(id, text)
    {
        _decision = decision;
    }

    public Decision GetDecision()
    {
        return _decision;
    }
}

class Ending : StoryNode
{
    public Ending(string id, string text)
        : base(id, text)
    {
    }
}
