using Newtonsoft.Json;
using PropertyData.Models;

namespace PropertyData
{
    public class ProviderB
    {
        public static async Task<string> GetPostcode(string address, string outcode = "")
        {
            HttpResponseMessage response = await HttpHandler.Request(HttpMethod.Get, $"https://api.os.uk/search/places/v1/find?key=uhPPCeLa5rCc1KaVRPNcYSYnzkDsNU7n&maxresults=25&matchprecision=3&query={address}{outcode}");

            if (!response.IsSuccessStatusCode) return null;

            string content = await response.Content.ReadAsStringAsync();

            AddressResultsList addressResults = JsonConvert.DeserializeObject<AddressResultsList>(content);

            addressResults.results.RemoveAll(x => x.DPA.MATCH < addressResults.results.Max(y => y.DPA.MATCH) || x.DPA.DEPENDENT_LOCALITY != addressResults.results.First().DPA.DEPENDENT_LOCALITY);

            List<string> possiblePostcodes = addressResults.results.Select(x => x.DPA.POSTCODE).Distinct().ToList();

            while (possiblePostcodes.Count > 1)
            {
                try
                {
                    possiblePostcodes = possiblePostcodes.Select(x => x.Remove(x.Length - 1)).Distinct().ToList();
                }
                catch (Exception ex)
                {
                    possiblePostcodes[0] = addressResults.results.First().DPA.POSTCODE;
                    continue;
                }
            }

            return possiblePostcodes.First();
        }
    }
}
