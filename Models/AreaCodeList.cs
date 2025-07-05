using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PropertyData.Models
{
    public class AreaCodeList
    {
        public List<AreaCode> matches { get; set; }
    }

    public class AreaCode
    {
        public string id { get; set; }

        public string type { get; set; }

        public string displayName { get; set; }
    }
}
