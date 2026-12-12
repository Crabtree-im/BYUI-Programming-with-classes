using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create addresses
        Address lectureLoc = new Address("123 University Ave", "Rexburg", "ID", "USA");
        Address receptionLoc = new Address("456 Celebration Rd", "Salt Lake City", "UT", "USA");
        Address outdoorLoc = new Address("789 Nature Trail", "Park City", "UT", "USA");

        // Create events
        Lecture lecture = new Lecture(
            "Introduction to C#",
            "Learn the basics of C# programming",
            "December 15, 2024",
            "10:00 AM",
            lectureLoc,
            "Dr. Sarah Johnson",
            150
        );

        Reception reception = new Reception(
            "Holiday Networking Mixer",
            "Join us for holiday refreshments and networking",
            "December 20, 2024",
            "6:00 PM",
            receptionLoc,
            "rsvp@company.com"
        );

        OutdoorGathering outdoorGathering = new OutdoorGathering(
            "Annual Picnic",
            "Enjoy outdoor games and activities with friends",
            "June 10, 2025",
            "12:00 PM",
            outdoorLoc,
            "Sunny, 75°F, light breeze"
        );

        // Add events to a list
        List<Event> events = new List<Event>();
        events.Add(lecture);
        events.Add(reception);
        events.Add(outdoorGathering);

        // Display all events
        Console.WriteLine("=== EVENT MANAGEMENT SYSTEM ===\n");

        foreach (Event evt in events)
        {
            Console.WriteLine("--- SHORT DESCRIPTION ---");
            Console.WriteLine(evt.GetShortDescription());
            Console.WriteLine("\n--- FULL DETAILS ---");
            Console.WriteLine(evt.GetFullDetails());
            Console.WriteLine("\n");
        }
    }
}