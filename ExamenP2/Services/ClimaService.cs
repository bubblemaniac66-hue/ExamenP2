using System;
using System.Globalization;
using System.Net.Http;
using System.Threading.Tasks;
using ExamenP2.Models;
using Newtonsoft.Json;

namespace ExamenP2.Services
{
    public class ClimaService
    {
        private static readonly HttpClient client = new HttpClient
        {
            BaseAddress = new Uri("https://api.open-meteo.com/v1/")
        };

        public async Task<RespuestaClima> GetCurrentAsync(double lat, double lon)
        {
            string latStr = lat.ToString(CultureInfo.InvariantCulture);
            string lonStr = lon.ToString(CultureInfo.InvariantCulture);

            string query = $"forecast?latitude={latStr}&longitude={lonStr}" +
                           "&current=temperature_2m,apparent_temperature,relative_humidity_2m,surface_pressure,wind_speed_10m,wind_direction_10m,cloud_cover,weather_code" +
                           "&timezone=auto";

            HttpResponseMessage response = await client.GetAsync(query);
            response.EnsureSuccessStatusCode();

            string json = await response.Content.ReadAsStringAsync();
            return JsonConvert.DeserializeObject<RespuestaClima>(json);
        }
    }
}