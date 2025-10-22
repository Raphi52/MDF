namespace MDF
{
    // ✅ NOUVELLE CLASSE pour les métadonnées de ville (AVANT Form1)
    public class CityMetadata
    {
        public double Latitude { get; }
        public double Longitude { get; }
        public string TimeZoneId { get; }
        public string UtcOffset { get; }
        public string[] AvailableIPhones { get; }

        public CityMetadata(double lat, double lon, string tzId, string utcOffset, string[] iphones)
        {
            Latitude = lat;
            Longitude = lon;
            TimeZoneId = tzId;
            UtcOffset = utcOffset;
            AvailableIPhones = iphones;
        }

        public TimeZoneInfo GetTimeZone()
        {
            try
            {
                return TimeZoneInfo.FindSystemTimeZoneById(TimeZoneId);
            }
            catch
            {
                return TimeZoneInfo.Local; // Fallback
            }
        }
    }
}