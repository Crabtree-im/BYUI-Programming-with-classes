using System;

class Cycling : Activity
{
    private double _speed;

    public Cycling(string date, int minutes, double speed)
        : base(date, minutes)
    {
        _speed = speed;
    }

    public double GetSpeedValue()
    {
        return _speed;
    }

    public void SetSpeedValue(double speed)
    {
        _speed = speed;
    }

    public override double GetSpeed()
    {
        return _speed;
    }

    public override double GetDistance()
    {
        return (_speed / 60) * _minutes;
    }

    public override string GetSummary()
    {
        return $"{_date} Cycling ({_minutes} min) - Distance {GetDistance():F1} miles, Speed: {GetSpeed():F1} mph, Pace: {GetPace():F1} min per mile";
    }
}
