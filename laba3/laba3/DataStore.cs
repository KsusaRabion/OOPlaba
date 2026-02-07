using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;

namespace laba3
{
    public static class DataStore
    {
        public static List<Event> Events = new List<Event>();
        private static string eventsPath = "events.json";

        public static void SaveEvents()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            var json = JsonSerializer.Serialize(Events, options);
            File.WriteAllText(eventsPath, json);
        }

        public static void LoadEvents()
        {
            if (File.Exists(eventsPath))
            {
                var json = File.ReadAllText(eventsPath);
                Events = JsonSerializer.Deserialize<List<Event>>(json) ?? new List<Event>();
            }
        }
    }
}
