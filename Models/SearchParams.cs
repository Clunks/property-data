using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static PropertyData.ProviderA;

namespace PropertyData.Models
{
    public class SearchParams
    {
        public int index { get; set; }

        public int finalStartIndex { get; set; }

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
}
