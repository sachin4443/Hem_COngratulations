namespace HemCongratulations.Services
{
    /// <summary>"Now" and "today" in India time (or Congratulations:TimeZone), never the server's own zone.</summary>
    public class IstClock
    {
        private readonly TimeZoneInfo _zone;

        public IstClock(IConfiguration config)
        {
            _zone = Resolve(config["Congratulations:TimeZone"]);
        }

        private static TimeZoneInfo Resolve(string? configured)
        {
            foreach (var id in new[] { configured, "Asia/Kolkata", "India Standard Time" })
            {
                if (string.IsNullOrWhiteSpace(id)) continue;
                try { return TimeZoneInfo.FindSystemTimeZoneById(id); }
                catch (TimeZoneNotFoundException) { }
                catch (InvalidTimeZoneException) { }
            }
            return TimeZoneInfo.CreateCustomTimeZone("IST", TimeSpan.FromMinutes(330), "India Standard Time", "IST");
        }

        public DateTime Now => TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, _zone);
        public DateTime Today => Now.Date;
    }
}
