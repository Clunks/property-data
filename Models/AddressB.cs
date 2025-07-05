using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropertyData.Models
{
    public class AddressResultsList
    {
        public List<AddressResult> results { get; set; }
    }

    public class AddressResult
    {
        public AddressB DPA { get; set; }
    }

    public class AddressB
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
}
