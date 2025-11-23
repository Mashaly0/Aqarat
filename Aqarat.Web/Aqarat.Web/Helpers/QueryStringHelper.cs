// Helpers/QueryStringHelper.cs
using System.Reflection;
using System.Text;

namespace Aqarat.Web.Helpers
{
    public static class QueryStringHelper
    {
        public static string Build(object obj)
        {
            if (obj == null) return string.Empty;

            var properties = obj.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public);
            var queryString = new StringBuilder("?");

            foreach (var prop in properties)
            {
                var value = prop.GetValue(obj, null)?.ToString();
              
                if (value != null)
                {
                    var _strvalue = value.ToString() == "؜-1" ? "-1" : value.ToString();
                    queryString.Append($"{prop.Name}={Uri.EscapeDataString(_strvalue)}&");
                }
            }

            return queryString.ToString().TrimEnd('&');
        }
    }
}