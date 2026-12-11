using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create Addresses
        Address address1 = new Address("123 University Way", "Rexburg", "ID", "USA");
        Address address2 = new Address("450 Grand Ave", "Salt Lake City", "UT", "USA");
        Address address3 = new Address("789 Park Trail", "Boise", "ID", "USA");

        // Create one event of each type
        Lecture lecture = new Lecture(
            "Future of Artificial Intelligence",
            "An in-depth look at generative models and software engineering.",
            "October 15, 2026",
            "6:00 PM",
            address1,
            "Dr. Jane Smith",
            250
        );

        Reception reception = new Reception(
            "Annual Tech Alumni Mixer",
            "Network with industry professionals and enjoy light refreshments.",
            "November 2, 2026",
            "7:30 PM",
            address2,
            "rsvp@techalumni.org"
        );

        OutdoorGathering outdoor = new OutdoorGathering(
            "Summer Solstice Community Picnic",
            "Live music, food trucks, and family games in the park.",
            "June 20, 2026",
            "12:00 PM",
            address3,
            "Sunny, high of 78°F with light breeze"
        );

        // Store events in a list to iterate through them
        List<Event> events = new List<Event> { lecture, reception, outdoor };

        foreach (Event ev in events)
        {
            Console.WriteLine("=========================================");
            Console.WriteLine("--- STANDARD DETAILS ---");
            Console.WriteLine(ev.GetStandardDetails());
            Console.WriteLine("\n--- FULL DETAILS ---");
            Console.WriteLine(ev.GetFullDetails());
            Console.WriteLine("\n--- SHORT DESCRIPTION ---");
            Console.WriteLine(ev.GetShortDescription());
            Console.WriteLine("=========================================\n");
        }
    }
}
