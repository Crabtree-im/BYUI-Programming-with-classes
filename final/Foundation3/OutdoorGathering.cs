using System;

class OutdoorGathering : Event
{
    private string _weatherForecast;

    public OutdoorGathering(string title, string description, string date, string time, Address address, string weatherForecast)
        : base(title, description, date, time, address)
    {
        _weatherForecast = weatherForecast;
    }

    public string GetWeatherForecast()
    {
        return _weatherForecast;
    }

    public void SetWeatherForecast(string weatherForecast)
    {
        _weatherForecast = weatherForecast;
    }

    public override string GetFullDetails()
    {
        string details = GetStandardDetails();
        details += $"\nEvent Type: Outdoor Gathering\n";
        details += $"Weather Forecast: {_weatherForecast}";
        return details;
    }

    public override string GetShortDescription()
    {
        return $"Outdoor Gathering - {_title} ({_date})";
    }
}
