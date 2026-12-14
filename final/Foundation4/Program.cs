using System;
using System.Collections.Generic;

namespace ExerciseTracking
{
    // 1. Base Activity Class
    public class Activity
    {
        private string _date;
        private int _minutes;

        public Activity(string date, int minutes)
        {
            _date = date;
            _minutes = minutes;
        }

        // Protected getter so derived classes can use _minutes for math without breaking encapsulation
        protected int GetMinutes()
        {
            return _minutes;
        }

        // Virtual methods to be overridden by derived classes
        public virtual double GetDistance()
        {
            return 0;
        }

        public virtual double GetSpeed()
        {
            return 0;
        }

        public virtual double GetPace()
        {
            return 0;
        }

        // Defined once in the base class and uses polymorphic methods
        public virtual string GetSummary()
        {
            return $"{_date} {GetType().Name} ({_minutes} min)- " +
                   $"Distance {GetDistance():0.0} miles, " +
                   $"Speed {GetSpeed():0.0} mph, " +
                   $"Pace: {GetPace():0.0} min per mile";
        }
    }

    // 2. Derived Class: Running
    public class Running : Activity
    {
        private double _distance; // in miles

        public Running(string date, int minutes, double distance)
            : base(date, minutes)
        {
            _distance = distance;
        }

        public override double GetDistance()
        {
            return _distance;
        }

        public override double GetSpeed()
        {
            return (_distance / GetMinutes()) * 60;
        }

        public override double GetPace()
        {
            return GetMinutes() / _distance;
        }
    }

    // 3. Derived Class: Cycling
    public class Cycling : Activity
    {
        private double _speed; // in mph

        public Cycling(string date, int minutes, double speed)
            : base(date, minutes)
        {
            _speed = speed;
        }

        public override double GetDistance()
        {
            return (_speed * GetMinutes()) / 60;
        }

        public override double GetSpeed()
        {
            return _speed;
        }

        public override double GetPace()
        {
            return 60 / _speed;
        }
    }

    // 4. Derived Class: Swimming
    public class Swimming : Activity
    {
        private int _laps; // 1 lap = 50 meters

        public Swimming(string date, int minutes, int laps)
            : base(date, minutes)
        {
            _laps = laps;
        }

        public override double GetDistance()
        {
            return _laps * 50.0 / 1000.0 * 0.62;
        }

        public override double GetSpeed()
        {
            return (GetDistance() / GetMinutes()) * 60;
        }

        public override double GetPace()
        {
            return GetMinutes() / GetDistance();
        }
    }

    // 5. Main Program Execution
    class Program
    {
        static void Main(string[] args)
        {
            // Create at least one activity of each type
            Running run = new Running("03 Nov 2022", 30, 3.0);
            Cycling cycle = new Cycling("04 Nov 2022", 45, 15.0);
            Swimming swim = new Swimming("05 Nov 2022", 40, 20);

            // Put each activity into the same list
            List<Activity> activities = new List<Activity>
            {
                run,
                cycle,
                swim
            };

            // Iterate through the list and call GetSummary() on each item
            Console.WriteLine("Exercise Activity Summaries:");
            Console.WriteLine("-------------------------------------------------------------------------");
            foreach (Activity activity in activities)
            {
                Console.WriteLine(activity.GetSummary());
            }
        }
    }
}

