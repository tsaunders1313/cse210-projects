using System;
using System.Collections.Generic;

namespace EventPlanning
{
    // 1. Address Class (Composition & Encapsulation)
    public class Address
    {
        private string _street;
        private string _city;
        private string _stateProvince;
        private string _country;

        public Address(string street, string city, string stateProvince, string country)
        {
            _street = street;
            _city = city;
            _stateProvince = stateProvince;
            _country = country;
        }

        public string GetFullAddress()
        {
            return $"{_street}, {_city}, {_stateProvince}, {_country}";
        }
    }

    // 2. Base Event Class
    public class Event
    {
        private string _title;
        private string _description;
        private string _date;
        private string _time;
        private Address _address;

        public Event(string title, string description, string date, string time, Address address)
        {
            _title = title;
            _description = description;
            _date = date;
            _time = time;
            _address = address;
        }

        // Standard details: Title, description, date, time, and address
        public string GetStandardDetails()
        {
            return $"Title: {_title}\n" +
                   $"Description: {_description}\n" +
                   $"Date: {_date} at {_time}\n" +
                   $"Address: {_address.GetFullAddress()}";
        }

        // Protected helpers so derived classes can build their custom messages without breaking encapsulation
        protected string GetTitle() => _title;
        protected string GetDate() => _date;

        public virtual string GetFullDetails()
        {
            return GetStandardDetails();
        }

        public virtual string GetShortDescription()
        {
            return $"Event: {_title} - {_date}";
        }
    }

    // 3. Derived Class: Lecture
    public class Lecture : Event
    {
        private string _speaker;
        private int _capacity;

        public Lecture(string title, string description, string date, string time, Address address, string speaker, int capacity)
            : base(title, description, date, time, address)
        {
            _speaker = speaker;
            _capacity = capacity;
        }

        public override string GetFullDetails()
        {
            return $"Event Type: Lecture\n" +
                   $"{GetStandardDetails()}\n" +
                   $"Speaker: {_speaker}\n" +
                   $"Capacity: {_capacity} seats";
        }

        public override string GetShortDescription()
        {
            return $"Lecture: {GetTitle()} ({GetDate()})";
        }
    }

    // 4. Derived Class: Reception
    public class Reception : Event
    {
        private string _rsvpEmail;

        public Reception(string title, string description, string date, string time, Address address, string rsvpEmail)
            : base(title, description, date, time, address)
        {
            _rsvpEmail = rsvpEmail;
        }

        public override string GetFullDetails()
        {
            return $"Event Type: Reception\n" +
                   $"{GetStandardDetails()}\n" +
                   $"RSVP Email: {_rsvpEmail}";
        }

        public override string GetShortDescription()
        {
            return $"Reception: {GetTitle()} ({GetDate()})";
        }
    }

    // 5. Derived Class: Outdoor Gathering
    public class OutdoorGathering : Event
    {
        private string _weatherForecast;

        public OutdoorGathering(string title, string description, string date, string time, Address address, string weatherForecast)
            : base(title, description, date, time, address)
        {
            _weatherForecast = weatherForecast;
        }

        public override string GetFullDetails()
        {
            return $"Event Type: Outdoor Gathering\n" +
                   $"{GetStandardDetails()}\n" +
                   $"Weather Forecast: {_weatherForecast}";
        }

        public override string GetShortDescription()
        {
            return $"Outdoor Gathering: {GetTitle()} ({GetDate()})";
        }
    }

    // 6. Main Program Execution
    class Program
    {
        static void Main(string[] args)
        {
            // Create Address objects
            Address lectureAddress = new Address("500 Innovation Way", "Seattle", "WA", "USA");
            Address receptionAddress = new Address("1200 Grand Blvd", "Chicago", "IL", "USA");
            Address outdoorAddress = new Address("450 Riverfront Park", "Austin", "TX", "USA");

            // Create one instance of each derived Event type
            Lecture techLecture = new Lecture(
                "Future of AI in Software",
                "An in-depth look at how machine learning is reshaping modern architecture.",
                "October 15, 2026",
                "6:00 PM",
                lectureAddress,
                "Dr. Elena Vance",
                150
            );

            Reception galaReception = new Reception(
                "Annual Tech Innovators Gala",
                "An evening of networking, live music, and hors d'oeuvres.",
                "November 4, 2026",
                "7:30 PM",
                receptionAddress,
                "rsvp@innovatorsgala.com"
            );

            OutdoorGathering summerFest = new OutdoorGathering(
                "Riverfront Community Picnic",
                "Bring your family and blankets for food trucks and acoustic sets.",
                "July 20, 2026",
                "12:00 PM",
                outdoorAddress,
                "Sunny and 78°F with a light breeze"
            );

            // Store events in a list to iterate through them cleanly
            List<Event> events = new List<Event> { techLecture, galaReception, summerFest };

            // Display all three marketing messages for each event
            foreach (Event ev in events)
            {
                Console.WriteLine("==================================================");
                Console.WriteLine("--- STANDARD DETAILS ---");
                Console.WriteLine(ev.GetStandardDetails());
                
                Console.WriteLine("\n--- FULL DETAILS ---");
                Console.WriteLine(ev.GetFullDetails());
                
                Console.WriteLine("\n--- SHORT DESCRIPTION ---");
                Console.WriteLine(ev.GetShortDescription());
                Console.WriteLine("==================================================\n");
            }
        }
    }
}

