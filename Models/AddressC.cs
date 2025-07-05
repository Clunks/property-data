namespace PropertyData.Models
{
    public class AddressC
    {
        public List<Result> results { get; set; }
        public StatusC status { get; set; }
    }

    public class Result
    {
        public Components components { get; set; }
        public int confidence { get; set; }
        public DistanceFromQ distance_from_q { get; set; }
        public string formatted { get; set; }
        public Geometry geometry { get; set; }
    }

    public class Components
    {
        public string _category { get; set; }
        public string _normalized_city { get; set; }
        public string _type { get; set; }
        public string city { get; set; }
        public string continent { get; set; }
        public string country { get; set; }
        public string country_code { get; set; }
        public string county { get; set; }
        public string county_code { get; set; }
        public string house_number { get; set; }
        public string postcode { get; set; }
        public string road { get; set; }
        public string state { get; set; }
        public string state_code { get; set; }
        public string suburb { get; set; }
        public string village { get; set; }
    }

    public class DistanceFromQ
    {
        public int meters { get; set; }
    }

    public class Geometry
    {
        public double lat { get; set; }
        public double lng { get; set; }
    }

    public class StatusC
    {
        public int code { get; set; }
        public string message { get; set; }
    }
}
