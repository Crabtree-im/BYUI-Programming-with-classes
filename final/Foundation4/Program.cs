using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create activities
        Activity running = new Running("03 Nov 2022", 30, 3.0);
        Activity cycling = new Cycling("04 Nov 2022", 45, 12.0);
        Activity swimming = new Swimming("05 Nov 2022", 60, 50);

        // Add activities to a list
        List<Activity> activities = new List<Activity>();
        activities.Add(running);
        activities.Add(cycling);
        activities.Add(swimming);

        // Display all activities
        Console.WriteLine("=== EXERCISE TRACKING SYSTEM ===\n");

        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}