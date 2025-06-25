using Newtonsoft.Json;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Text.RegularExpressions;

namespace PropertyData
{
    public class ProviderA
    {
        public class AreaCode
        {
            public string id { get; set; }

            public string type { get; set; }

            public string displayName { get; set; }
        }

        public class AreaCodeList
        {
            public List<AreaCode> matches { get; set; }
        }

        public class PropertyDetails
        {
            public string Postcode { get; set; }

            public string FloorPlan { get; set; }

            public ObservableCollection<string> Images { get; set; } = new ObservableCollection<string>();

            public string PropertyLink { get; set; }

            public int ListPrice { get; set; }

            public string Address { get; set; }

            public string PropertyType { get; set; }

            public int Bedrooms { get; set; }

            public int Bathrooms { get; set; }

            public string Description { get; set; }

            public string DateAdded { get; set; }

            public string AgentPhone { get; set; }

            //TEMP
            public int PostcodeAverageRent6 { get; set; }
        }

        public class SearchParams
        {
            public int index { get; set; }

            public int sortType { get; set; }

            public AreaCode AreaCode { get; set; }

            public string postcode { get; set; }

            public decimal postcodeRange { get; set; }

            public int priceMin { get; set; }

            public int priceMax { get; set; }

            public decimal yieldMin { get; set; }

            public int bedroomsMin { get; set; }

            public int bedroomsMax { get; set; }

            public int bathroomsMin { get; set; }

            public int bathroomsMax { get; set; }

            public List<string> propertyTypes { get; set; }

            public List<string> searchTerms { get; set; }

            public SearchParams()
            {
                this.propertyTypes = new List<string>();
                this.searchTerms = new List<string>();
            }
        }

        public static async Task<AreaCode> GetPropertyCode(string postcode)
        {
            HttpResponseMessage response = await HttpHandler.Request(HttpMethod.Get, $"https://los.rightmove.co.uk/typeahead?query={postcode.Replace(' ', '+')}&limit=1");

            if (!response.IsSuccessStatusCode) return null;

            return JsonConvert.DeserializeObject<AreaCodeList>(response.Content.ReadAsStringAsync().Result).matches.First();
        }

        public static async Task<ObservableCollection<PropertyDetails>> GetPropertyData(SearchParams searchParams)
        {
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
                

            ObservableCollection<PropertyDetails> properties = new ObservableCollection<PropertyDetails>();

            HttpResponseMessage response = await HttpHandler.Request(HttpMethod.Get, $"https://www.rightmove.co.uk/property-for-sale/find.html?{query}");

            if (!response.IsSuccessStatusCode) return null;

            string content = response.Content.ReadAsStringAsync().Result;

            List<string> PropertiesHtml = content.Split("PropertyCard_propertyCardContainer__VSRSA").ToList();
            PropertiesHtml.RemoveAt(0);

            foreach (string propertyHtml in PropertiesHtml)
            {
                if (propertyHtml.Contains("PropertyCard_featured__4WZyp")) continue;

                PropertyDetails property = new PropertyDetails();

                // Floor Plan
                property.FloorPlan = new Regex(@"floorplan.*?src=""([\S\s]*?)""").Match(propertyHtml).Groups[1].Value;

                //Images
                foreach (Match image in new Regex(@"PropertyCardImage_slide__B8bBX.*?src=""([\S\s]*?)""").Matches(propertyHtml))
                {
                    property.Images.Add(image.Groups[1].Value);
                }

                // Property Link
                property.PropertyLink = $"https://www.rightmove.co.uk{new Regex(@"href=""(/properties/[\S\s]*?)""").Match(propertyHtml).Groups[1].Value}";

                // Price
                int.TryParse(new Regex(@"\D").Replace(new Regex(@"PropertyPrice_price__VL65t.*?>([\S\s]*?)<").Match(propertyHtml).Groups[1].Value, string.Empty), out int listPrice);
                property.ListPrice = listPrice;

                // Address
                property.Address = new Regex(@"PropertyAddress_address__LYRPq.*?>([\S\s]*?)<").Match(propertyHtml).Groups[1].Value;

                // Property Type
                property.PropertyType = new Regex(@"PropertyInformation_propertyType__u8e76.*?>([\S\s]*?)<").Match(propertyHtml).Groups[1].Value;

                // Bedrooms
                int.TryParse(new Regex(@"PropertyInformation_bedroomsCount___2b5R.*?>([\S\s]*?)<").Match(propertyHtml).Groups[1].Value, out int bedrooms);
                property.Bedrooms = bedrooms;

                // Bathrooms
                int.TryParse(new Regex(@"PropertyInformation_bathContainer__ut8VY.*?in property.*?>([\S\s]*?)<").Match(propertyHtml).Groups[1].Value, out int bathrooms);
                property.Bathrooms = bathrooms;

                // Description
                property.Description = new Regex(@"PropertyCardSummary_summary__oIv57.*?>([\S\s]*?)<").Match(propertyHtml).Groups[1].Value;

                // DateAdded
                property.DateAdded = new Regex(@"MarketedBy_addedOrReduced__Vtc9o.*?>([\S\s]*?)<").Match(propertyHtml).Groups[1].Value;

                // Agent Phone
                property.AgentPhone = new Regex(@"CallAgent_phoneLinkDesktop__gFFNQ.*?<span>([\S\s]*?)<").Match(propertyHtml).Groups[1].Value.Replace(" ","");

                //TEMP
                Random r = new Random();
                property.PostcodeAverageRent6 = (int)Math.Round(r.Next(20, 70) / 1000m * property.ListPrice / 12, 0);

                properties.Add(property);
            }

            return properties;
        }
    }
}  
