using Newtonsoft.Json;
using PropertyData.Models;

namespace PropertyData
{
    public static class ProviderC
    {
        public static async Task<Components> GetAddressDetails(Models.Location location)
        {
            HttpResponseMessage response = await HttpHandler.Request(HttpMethod.Get, $"https://www.gps-coordinates.net/geoproxy?q={location.latitude}+{location.longitude}");

            if (!response.IsSuccessStatusCode) return null;

            string content = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<AddressC>(content).results.First().components;
        }
    }
}
