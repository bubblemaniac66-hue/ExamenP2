namespace ExamenP2.Models
{
    public class RespuestaClima
    {
        public double latitude { get; set; }
        public double longitude { get; set; }
        public string timezone { get; set; }
        public int utc_offset_seconds { get; set; }
        public ClimaActual current { get; set; }
    }

    public class ClimaActual
    {
        public string time { get; set; }
        public double temperature_2m { get; set; }
        public double apparent_temperature { get; set; }
        public int relative_humidity_2m { get; set; }
        public double surface_pressure { get; set; }
        public double wind_speed_10m { get; set; }
        public int wind_direction_10m { get; set; }
        public int cloud_cover { get; set; }
        public int weather_code { get; set; }
    }
}