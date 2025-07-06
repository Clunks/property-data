using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace PropertyData
{
    public static class Util
    {
        public static bool LightTheme { get; set; }

        public static JsonSerializerSettings IgnoreNull { get; set; } = new JsonSerializerSettings
        {
            NullValueHandling = NullValueHandling.Ignore
        };

        public static string HtmlToText (string text)
        {
            text = new Regex(pattern: @"<p>Brochures.*").Replace(text, string.Empty);

            text = new Regex(pattern: @">[\s]+").Replace(text, ">");
            text = new Regex(pattern: @"[\s]+<").Replace(text, "<");

            text = new Regex(pattern: @"<br />").Replace(text, "\n");

            text = new Regex(pattern: @"<div>").Replace(text, "\n");
            text = new Regex(pattern: @"</div>").Replace(text, "\n");

            text = new Regex(pattern: @"</p><p>").Replace(text, "\n\n");

            text = new Regex(pattern: @"\n\n<p>").Replace(text, "\n\n");
            text = new Regex(pattern: @"</p>\n\n").Replace(text, "\n\n");

            text = new Regex(pattern: @"<p>").Replace(text, "\n\n");
            text = new Regex(pattern: @"</p>").Replace(text, "\n\n");

            text = new Regex(pattern: @"<.*?>").Replace(text, string.Empty);

            text = text.Trim();

            return text;
        }
    }
}
