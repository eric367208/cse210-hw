using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        // Create at least one activity of each type
        Running run = new Running("03 Nov 2026", 30, 3.0);
        Cycling bike = new Cycling("04 Nov 2026", 45, 15.0);
        Swimming swim = new Swimming("05 Nov 2026", 40, 20);

        // Put all activities in the same list
        List<Activity> activities = new List<Activity>
        {
            run,
            bike,
            swim
        };

        // Iterate through the list and call GetSummary() polymorphically
        foreach (Activity activity in activities)
        {
            Console.WriteLine(activity.GetSummary());
        }
    }
}
