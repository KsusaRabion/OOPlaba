using System;

namespace laba3
{
    public class Event
    {
        public string Title { get; set; }
        public DateTime DateTime { get; set; }
        public string Location { get; set; }
        public string Reminder { get; set; }

        public override string ToString()
        {
            return $"{Title} — {DateTime:g} — {Location}";
        }
    }
}
