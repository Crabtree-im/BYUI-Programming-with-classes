using System;

class Running : Activity
{
    private double _distance;

    public Running(string date, int minutes, double distance)
        : base(date, minutes)
    {
        _distance = distance;
    }

    public double GetDistanceValue()
    {
        return _distance;
    }

    public void SetDistanceValue(double distance)
    {
        _distance = distance;
    }

    public override double GetDistance()
    {
        return _distance;
    }

    public override string GetSummary()
    {
        return $"{_date} Running ({_minutes} min) - Distance {GetDistance():F1} miles, Speed: {GetSpeed():F1} mph, Pace: {GetPace():F1} min per mile";
    }
}
