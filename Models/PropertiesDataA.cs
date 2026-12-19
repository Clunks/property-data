using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System.Collections.ObjectModel;
using System.Reflection.Metadata;
using System.Text.RegularExpressions;

namespace PropertyData.Models
{
    public class PropertiesDataA
    {
        public Props props { get; set; }
    }

    public class Props
    {
        public PageProps pageProps { get; set; }
    }

    public class PageProps
    {

        public SearchResults searchResults { get; set; }
    }

    public class SearchResults
    {
        public string countryCode { get; set; }
        public int countryId { get; set; }
        public Pagination pagination { get; set; }
        public List<PropertiesDetails> properties { get; set; }
    }

    public class Pagination
    {
        public string last { get; set; }
        public string next { get; set; }
    }

    // *******************************************
    public class PropertiesDetails
    {
        public int id { get; set; }
        public int bedrooms { get; set; }
        public int bathrooms { get; set; }
        public int numberOfFloorplans { get; set; }
        public int numberOfVirtualTours { get; set; }
        public string summary { get; set; }
        public string _summary
        {
            get
            {
                return propertyDetails?.text?.descriptionText ?? summary;
            }
            set;
        }
        public string displayAddress { get; set; }
        public string countryCode { get; set; }
        public Location location { get; set; }
        public List<Image> images { get; set; } //ObservableCollection
        public string propertySubType { get; set; }
        public Tenure tenure { get; set; }
        public Price price { get; set; }
        public bool premiumListing { get; set; }
        public bool featuredProperty { get; set; }
        public Customer customer { get; set; }
        public string propertyUrl { get; set; }
        public string addedOrReduced { get; set; }

        public Components components { get; set; }

        public PropertyDetails propertyDetails { get; set; }

        public List<SoldPropertyTransaction> soldPropertyTransactions { get; set; }

        public int areaSalesAverage { get; set; }

        public int areaRentAverage { get; set; } 

        public int currentRent { get; set; }

        // *******************************************
        #region Search
        public decimal PredictedYeild
        {
            get
            {
                return Math.Round(areaRentAverage * 12m / price.amount, 3);
            }
        }

        public decimal CurrentGrowth
        {
            get
            {
                if (soldPropertyTransactions == null || soldPropertyTransactions.Count == 0) return 0m;

                return Math.Round(((decimal)price.amount / soldPropertyTransactions[0].soldPriceInt) - 1, 3);
            }
        }

        public decimal CurrentGrowthAnnual
        {
            get
            {
                if (soldPropertyTransactions == null || soldPropertyTransactions.Count == 0) return 0m;

                return Math.Round(CurrentGrowth / Math.Max(1, DateTime.UtcNow.Year - int.Parse(soldPropertyTransactions[0].year)), 3);
            }
        }

        public decimal SalesDiscount
        {
            get
            {
                if (areaSalesAverage == 0) return 0;
                return Math.Round(1 - ((decimal)price.amount / areaSalesAverage), 3);
            }
        }

        public int SearchScore // need to account for no sold data ie 0 score
        {
            get
            {
                int a = PredictedYeild < 0.06m ? (int)PredictedYeild * 1000 : 60;
                int b = CurrentGrowthAnnual < -0.05m ? -15 : CurrentGrowthAnnual < 0.05m ? (int)CurrentGrowthAnnual * 300 : 15;
                int c = SalesDiscount < 0.15m ? -15 : SalesDiscount < 0.15m ? (int)SalesDiscount * 100 : 15;
                return a + b + c;
            }
        }

        public Color SearchScoreColor
        {
            get
            {
                if (SearchScore > 100) return Color.FromRgb(120, 81, 169);

                decimal scoreDecimal = SearchScore / 100m;

                int redValue = scoreDecimal < 0.5m ? 255 : (int)Math.Round(255 * (2 * (1 - scoreDecimal)));
                int greenValue = scoreDecimal > 0.5m ? 255 : (int)Math.Round(255 * (2 * scoreDecimal));

                return Color.FromRgb(redValue, greenValue, 0);
            }
        }
        #endregion

        #region Portfolio
        public decimal CurrentYeild
        {
            get
            {
                if (soldPropertyTransactions == null || soldPropertyTransactions.Count == 0) return 0m;

                return Math.Round(currentRent * 12m / soldPropertyTransactions[0].soldPriceInt, 3);
            }
        }

        public decimal PredictedGrowth
        {
            get
            {
                if (soldPropertyTransactions == null || soldPropertyTransactions.Count == 0) return 0m;

                return Math.Round(((decimal)areaSalesAverage / soldPropertyTransactions[0].soldPriceInt) - 1, 3);
            }
        }

        public decimal PredictedGrowthAnnual
        {
            get
            {
                if (soldPropertyTransactions == null || soldPropertyTransactions.Count == 0) return 0m;

                return Math.Round(PredictedGrowth / Math.Min(1, DateTime.UtcNow.Year - int.Parse(soldPropertyTransactions[0].year)), 3);
            }
        }

        public decimal RentalPremium
        {
            get
            {
                if (areaRentAverage == 0) return 0;
                return Math.Round(((decimal)currentRent / areaRentAverage) - 1, 3);
            }
        }

        public int PortfolioScore
        {
            get
            {
                int a = CurrentYeild < 0.06m ? (int)CurrentYeild * 1000 : 60;
                int b = PredictedGrowthAnnual < -0.05m ? -15 : PredictedGrowthAnnual < 0.05m ? (int)PredictedGrowthAnnual * 300 : 15;
                int c = RentalPremium < -0.15m ? -15 : RentalPremium < 0.15m ? (int)RentalPremium * 100 : 15;
                return a + b + c;
            }
        }

        public Color PortfolioScoreColor
        {
            get
            {
                if (PortfolioScore > 100) return Color.FromRgb(120, 81, 169);

                decimal scoreDecimal = PortfolioScore / 100m;

                int redValue = scoreDecimal < 0.5m ? 255 : (int)Math.Round(255 * (2 * (1 - scoreDecimal)));
                int greenValue = scoreDecimal > 0.5m ? 255 : (int)Math.Round(255 * (2 * scoreDecimal));

                return Color.FromRgb(redValue, greenValue, 0);
            }
        }
        #endregion

        //public Color ScoreBorder
        //{
        //    get
        //    {
        //        //App.Current.Resources.TryGetValue("Foreground", out object foreground);

        //        //return App.Current.RequestedTheme == AppTheme.Light ? (Color)foreground : ScoreColor;
        //        return ScoreColor;
        //    }
        //}

        public string Size
        {
            get
            {
                if (propertyDetails == null) return null;
                return propertyDetails.sizings.Find(x => x.unit == "sqft").maximumSize > 0 ? $"{propertyDetails.sizings.Find(x => x.unit == "sqft").maximumSize:N0} sq ft" : propertyDetails.sizings.Find(x => x.unit == "sqm").maximumSize > 0 ? $"{propertyDetails.sizings.Find(x => x.unit == "sqm").maximumSize:N0} sq m" : "Ask agent";
            }
        }
        // *******************************************

    }

    public class Location
    {
        public double latitude { get; set; }
        public double longitude { get; set; }
    }

    public class Image
    {
        public string srcUrl { get; set; }
    }

    public class Tenure
    {
        public string tenureType { get; set; }
        public int yearsRemainingOnLease { get; set; }
    }

    public class Price
    {
        public int amount { get; set; }
        public string currencyCode { get; set; }
    }

    public class Customer
    {
        public int branchId { get; set; }
        public string contactTelephone { get; set; }
        public string branchDisplayName { get; set; }
        public string branchName { get; set; }
        public string brandTradingName { get; set; }
        public string brandPlusLogoUrl { get; set; }
    }

    // *******************************************
    public class PropertyDataA
    {
        public PropertyDetails propertyData { get; set; }
    }

    public class PropertyDetails
    {
        public string id { get; set; }
        public string encId { get; set; }
        public string addressId { get; set; }
        public StatusA status { get; set; }
        public Text text { get; set; }
        public AddressA address { get; set; }
        public List<string> keyFeatures { get; set; }
        public List<Url> floorplans { get; set; }
        public List<Nearest> nearestAirports { get; set; }
        public List<Nearest> nearestStations { get; set; }
        public List<Sizing> sizings { get; set; }
        public List<Url> epcGraphs { get; set; }
        public Tenure tenure { get; set; }
        public SharedOwnership sharedOwnership { get; set; }
        public LivingCosts livingCosts { get; set; }
        public Features features { get; set; }
    }

    public class StatusA
    {
        public bool published { get; set; }
        public bool archived { get; set; }
    }

    public class Text
    {
        public string description { get; set; }
        public string descriptionText 
        {
            get
            {
                return new Regex(@"<.*?>").Replace(description, "\n").Trim();
            }
        }
    }

    public class AddressA
    {
        public string displayAddress { get; set; }
        public string countryCode { get; set; }
        public int deliveryPointId { get; set; }
        public string ukCountry { get; set; }
        public string outcode { get; set; }
        public string incode { get; set; }
    }

    public class Url
    {
        public string url { get; set; }
    }

    public class Nearest
    {
        public string name { get; set; }
        public List<string> types { get; set; }
        public double distance { get; set; }
        public string unit { get; set; }
    }

    public class Sizing
    {
        public string unit { get; set; }
        public string displayUnit { get; set; }
        public double minimumSize { get; set; }
        public double maximumSize { get; set; }
    }

    public class SharedOwnership
    {
        public bool sharedOwnershipFlag { get; set; }
        public object ownershipPercentage { get; set; } // MISSING
        public object rentPrice { get; set; } // MISSING
        public string rentFrequency { get; set; }
    }

    public class LivingCosts
    {
        public bool councilTaxExempt { get; set; }
        public bool councilTaxIncluded { get; set; }
        public object annualGroundRent { get; set; } // MISSING
        public object groundRentReviewPeriodInYears { get; set; } // MISSING
        public object groundRentPercentageIncrease { get; set; } // MISSING
        public int annualServiceCharge { get; set; }
        public string councilTaxBand { get; set; }
        public object domesticRates { get; set; } // MISSING
    }

    public class Features
    {
        public List<Feature> electricity { get; set; }
        public string electricityValue
        {
            get
            {
                return electricity.Count > 0 ? electricity[0].displayText : "Ask Agent";
            }
        }

        public List<Feature> water { get; set; }
        public string waterValue
        {
            get
            {
                return water.Count > 0 ? water[0].displayText : "Ask Agent";
            }
        }

        public List<Feature> sewerage { get; set; }
        public string sewerageValue
        {
            get
            {
                return sewerage.Count > 0 ? sewerage[0].displayText : "Ask Agent";
            }
        }

        public List<Feature> heating { get; set; }
        public string heatingValue
        {
            get
            {
                return heating.Count > 0 ? heating[0].displayText : "Ask Agent";
            }
        }

        public List<Feature> accessibility { get; set; }
        public string accessibilityValue
        {
            get
            {
                return accessibility.Count > 0 ? accessibility[0].displayText : "Ask Agent";
            }
        }

        public List<Feature> parking { get; set; }
        public string parkingValue
        {
            get
            {
                return parking.Count > 0 ? parking[0].displayText : "Ask Agent";
            }
        }

        public List<Feature> garden { get; set; }
        public string gardenValue
        {
            get
            {
                return garden.Count > 0 ? garden[0].displayText : "Ask Agent";
            }
        }

        public Risks risks { get; set; }
        public Obligations obligations { get; set; }
    }

    public class Feature
    {
        public string alias { get; set; }
        public string displayText { get; set; }
    }

    public class Risks
    {
        public bool floodedInLastFiveYears { get; set; }
        public bool floodDefences { get; set; }
        public List<object> floodSources { get; set; } // MISSING
    }

    public class Obligations
    {
        public bool listed { get; set; }
        public bool restrictions { get; set; }
        public bool requiredAccess { get; set; }
        public bool rightsOfWay { get; set; }
    }

    // *******************************************
    public class SaleHistory
    {
        public List<SoldPropertyTransaction> soldPropertyTransactions { get; set; }
    }

    public class SoldPropertyTransaction
    {
        public string year { get; set; }
        public string soldPrice { get; set; }
        public string percentageChange { get; set; }

        public int soldPriceInt
        {
            get
            {
                return int.Parse(new Regex(@"\D").Replace(soldPrice, string.Empty));
            }
        }
    }

    // *******************************************
    public class SalesAverage
    {
        public LoaderData loaderData { get; set; }
    }

    public class LoaderData
    {
        [JsonProperty("property-search-by-location")]
        public SearchResult propertysearchbylocation { get; set; }
    }

    public class SearchResult
    {
        public int count { get; set; }
        public List<AverageProperty> properties { get; set; }
        public PaginationSalesAverage pagination { get; set; }
    }

    public class AverageProperty
    {
        public string address { get; set; }
        public string propertyType { get; set; }
        public int bedrooms { get; set; }
        public int bathrooms { get; set; }
        //public List<Transaction> transactions { get; set; }
        public Transaction latestTransaction { get; set; }
    }

    public class PaginationSalesAverage
    {
        public int current { get; set; }
        public int last { get; set; }
        public int total { get; set; }
    }

    public class Transaction
    {
        public string displayPrice { get; set; }
        public string dateSold { get; set; }
        public string tenure { get; set; }
        public bool newBuild { get; set; }

        public int soldPriceInt
        {
            get
            {
                return int.Parse(new Regex(@"\D").Replace(displayPrice, string.Empty));
            }
        }
    }

    // *******************************************
    public class AreaAverages()
    {
        //public int PostcodeAverageSale6 { get; set; }

        //public int PostcodeAverageSale12 { get; set; }

        //public int PostcodeAverageSale24 { get; set; }

        public int PostcodeAverageRent6 { get; set; }

        //public int PostcodeAverageRent12 { get; set; }

        //public int PostcodeAverageRent24 { get; set; }
    }
}
