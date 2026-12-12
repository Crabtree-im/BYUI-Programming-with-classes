using System;

class Reception : Event
{
    private string _rsvpEmail;

    public Reception(string title, string description, string date, string time, Address address, string rsvpEmail)
        : base(title, description, date, time, address)
    {
        _rsvpEmail = rsvpEmail;
    }

    public string GetRsvpEmail()
    {
        return _rsvpEmail;
    }

    public void SetRsvpEmail(string rsvpEmail)
    {
        _rsvpEmail = rsvpEmail;
    }

    public override string GetFullDetails()
    {
        string details = GetStandardDetails();
        details += $"\nEvent Type: Reception\n";
        details += $"RSVP Email: {_rsvpEmail}";
        return details;
    }

    public override string GetShortDescription()
    {
        return $"Reception - {_title} ({_date})";
    }
}
