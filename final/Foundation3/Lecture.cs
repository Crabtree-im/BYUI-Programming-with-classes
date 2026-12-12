using System;

class Lecture : Event
{
    private string _speaker;
    private int _capacity;

    public Lecture(string title, string description, string date, string time, Address address, string speaker, int capacity)
        : base(title, description, date, time, address)
    {
        _speaker = speaker;
        _capacity = capacity;
    }

    public string GetSpeaker()
    {
        return _speaker;
    }

    public void SetSpeaker(string speaker)
    {
        _speaker = speaker;
    }

    public int GetCapacity()
    {
        return _capacity;
    }

    public void SetCapacity(int capacity)
    {
        _capacity = capacity;
    }

    public override string GetFullDetails()
    {
        string details = GetStandardDetails();
        details += $"\nEvent Type: Lecture\n";
        details += $"Speaker: {_speaker}\n";
        details += $"Capacity: {_capacity}";
        return details;
    }

    public override string GetShortDescription()
    {
        return $"Lecture - {_title} ({_date})";
    }
}
