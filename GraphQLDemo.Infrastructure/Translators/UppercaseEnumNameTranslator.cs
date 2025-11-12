using Npgsql;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace GraphQLDemo.Infrastructure.Translators
{
    public class UppercaseEnumNameTranslator : INpgsqlNameTranslator
    {
        public string TranslateMemberName(string clrName) => clrName.ToUpper();

        public string TranslateTypeName(string clrName) => ToSnakeCase(clrName);

        private string ToSnakeCase(string str)
        {
            if (string.IsNullOrEmpty(str))
                return str;

            // Step 1: Add underscore between lowercase/number and uppercase
            string result = Regex.Replace(str, "([a-z0-9])([A-Z])", "$1_$2");

            // Step 2: Add underscore between consecutive uppercase letters followed by lowercase letters
            // e.g., "XMLParser" -> "XML_Parser"
            result = Regex.Replace(result, "([A-Z]+)([A-Z][a-z])", "$1_$2");

            // Convert to lowercase
            return result.ToLower();
        }
    }
}
