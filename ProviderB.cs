using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using static PropertyData.ProviderA;

namespace PropertyData
{
    public class ProviderB
    {
        public class Address
        {
            public string UPRN { get; set; }
            public string BUILDING_NUMBER { get; set; }
            public string THOROUGHFARE_NAME { get; set; }
            public string DEPENDENT_LOCALITY { get; set; }
            public string POST_TOWN { get; set; }
            public string POSTCODE { get; set; }
            public double X_COORDINATE { get; set; }
            public double Y_COORDINATE { get; set; }
            public double MATCH { get; set; }
        }

        public class AddressResult
        {
            public Address DPA { get; set; }
        }

        public class AddressResultsList
        {
            public List<AddressResult> results { get; set; }
        }

        public static async Task<string> GetPostcode(string address, string outcode = "")
        {
            HttpResponseMessage response = await HttpHandler.Request(HttpMethod.Get, $"https://api.os.uk/search/places/v1/find?key=uhPPCeLa5rCc1KaVRPNcYSYnzkDsNU7n&maxresults=25&matchprecision=3&query={address}{outcode}");

            if (!response.IsSuccessStatusCode) return null;

            AddressResultsList addressResults = JsonConvert.DeserializeObject<AddressResultsList>(response.Content.ReadAsStringAsync().Result);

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
