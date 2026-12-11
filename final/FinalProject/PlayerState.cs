using System.Collections.Generic;

class PlayerState
{
    private HashSet<string> _flags = new HashSet<string>();

    public void SetFlag(string flag)
    {
        _flags.Add(flag);
    }

    public bool HasFlag(string flag)
    {
        return _flags.Contains(flag);
    }
}
