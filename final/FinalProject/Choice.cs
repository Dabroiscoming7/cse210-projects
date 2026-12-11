class Choice
{
    private string _text;
    private string _requiredFlag;
    private string _flagToSet;
    private string _destinationId;

    public Choice(string text, string requiredFlag, string flagToSet, string destinationId)
    {
        _text = text;
        _requiredFlag = requiredFlag;
        _flagToSet = flagToSet;
        _destinationId = destinationId;
    }

    public string GetText()
    {
        return _text;
    }

    public bool IsAvailable(PlayerState state)
    {
        return string.IsNullOrEmpty(_requiredFlag)
            || state.HasFlag(_requiredFlag);
    }

    public void Apply(PlayerState state)
    {
        if (!string.IsNullOrEmpty(_flagToSet))
        {
            state.SetFlag(_flagToSet);
        }
    }

    public string GetDestinationId()
    {
        return _destinationId;
    }
}
