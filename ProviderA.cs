using Newtonsoft.Json;
using PropertyData.Models;
using System.Text.RegularExpressions;

namespace PropertyData
{
    public static class ProviderA
    {
        static public List<string> Distances = new List<string>
        {
            "",
            "&radius=0.25",
            "&radius=0.5",
            "&radius=1",
            "&radius=3",
            "&radius=5"
        };

        public static async Task<AreaCode> GetPropertyCode(string postcode)
        {
            HttpResponseMessage response = await HttpHandler.Request(HttpMethod.Get, $"https://los.rightmove.co.uk/typeahead?query={postcode.Replace(' ', '+')}&limit=1");

            if (!response.IsSuccessStatusCode) return null;

            string content = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<AreaCodeList>(content).matches.First();
        }

        public static async Task<SearchResults> GetPropertiesData(SearchParams searchParams)
        {
            // Create query
            string query = $"locationIdentifier={searchParams.AreaCode.type}%5E{searchParams.AreaCode.id}";
            if (searchParams.index > 0) query += $"&index={searchParams.index}";
            if (searchParams.sortType > 0) query += $"&sortType={searchParams.sortType}";
            if (searchParams.postcodeRange > 0) query += $"&radius={searchParams.postcodeRange}";
            if (searchParams.priceMin > 0) query += $"&minPrice={searchParams.priceMin}";
            if (searchParams.priceMax > 0) query += $"&maxPrice={searchParams.priceMax}";
            if (searchParams.bedroomsMin > 0) query += $"&minBedrooms={searchParams.bedroomsMin}";
            if (searchParams.bedroomsMax > 0) query += $"&maxBedrooms={searchParams.bedroomsMax}";
            if (searchParams.bathroomsMin > 0) query += $"&minBathrooms={searchParams.bathroomsMin}";
            if (searchParams.bathroomsMax > 0) query += $"&maxBathrooms={searchParams.bathroomsMax}";
            if (searchParams.propertyTypes.Count > 0) query += $"&propertyTypes={string.Join("%2C", searchParams.propertyTypes)}";

            //if () query += $"&maxDaysSinceAdded={""}";
            //if () query += $"&_includeSSTC={""}"; //on or off
            //if () query += $"&tenureTypes={""}";
            //if () query += $"&mustHave={""}";
            //if () query += $"&dontShow={""}";

            // Request data
            HttpResponseMessage response = await HttpHandler.Request(HttpMethod.Get, $"https://www.rightmove.co.uk/property-for-sale/find.html?{query}");

            if (!response.IsSuccessStatusCode) return (null);

            string content = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<PropertiesDataA>(new Regex(@"<script id=""__NEXT_DATA__"" type=""application/json"">(.*)</script>").Match(content).Groups[1].Value).props.pageProps.searchResults;
        }

        public static async Task<PropertyDetails> GetPropertyData(PropertiesDetails property)
        {
            HttpResponseMessage response = await HttpHandler.Request(HttpMethod.Get, $"https://www.rightmove.co.uk{property.propertyUrl}");

            if (!response.IsSuccessStatusCode) return null;

            string content = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<PropertyDataA>(new Regex(@"window\.__PAGE_MODEL = (.*)").Match(content).Groups[1].Value.TrimEnd(';'), Util.IgnoreNull).propertyData;
        }

        public static async Task<List<SoldPropertyTransaction>> GetSaleHistory(string encId)
        {
            HttpResponseMessage response = await HttpHandler.Request(HttpMethod.Get, $"https://www.rightmove.co.uk/properties/api/soldProperty/transactionHistory?encId={encId}");

            if (!response.IsSuccessStatusCode) return null;

            string content = await response.Content.ReadAsStringAsync();

            return JsonConvert.DeserializeObject<SaleHistory>(content).soldPropertyTransactions;
        }

        public static async Task<int> GetAverageSale(PropertiesDetails property, int dist = 0)
        {
            string query = $"{property.propertyDetails.address.outcode}{property.propertyDetails.address.incode}?soldIn=1";
            if (!string.IsNullOrEmpty(property.tenure.tenureType)) query += $"&tenure={property.tenure.tenureType.ToUpper()}";
            if (!string.IsNullOrEmpty(property.propertySubType)) query += $"&propertyType={property.propertySubType.ToUpper()}";
            query += Distances[dist];

            HttpResponseMessage response = await HttpHandler.Request(HttpMethod.Get, $"https://www.rightmove.co.uk/house-prices/{query}");

            if (!response.IsSuccessStatusCode) return 0;

            string content = await response.Content.ReadAsStringAsync();

            string g = new Regex(@"JSON.parse.*?({.*})""").Match(content).Groups[1].Value.Replace(@"\", "");

            List<AverageProperty> properties = JsonConvert.DeserializeObject<SalesAverage>(new Regex(@"JSON.parse.*?({.*})""").Match(content).Groups[1].Value.Replace(@"\", ""), Util.IgnoreNull).loaderData.propertysearchbylocation.properties;

            properties.RemoveAll(x => x.bedrooms != property.bedrooms);

            if (properties.Count < 5 && dist + 1 < Distances.Count)
                return await GetAverageSale(property, dist + 1);

            else
                return (int)Math.Round(properties.Select(x => x.latestTransaction.soldPriceInt).ToList().Average(), 0);
        }
    }
}  
