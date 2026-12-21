
using System;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;


namespace RazorPageBlackpoolWebsite.Controllers.Helpers
{
    public static class deliveryResponseSanitizer
    {
        private static readonly HashSet<string> SensitiveVersionFields =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "createdBy", "modifiedBy", "publishedBy",
                "lastModifiedBy", "lastEditedBy",
                "editor", "editorName"
            };

        // Fields directly under sys (siblings of sys.version) that must be removed.
        private static readonly HashSet<string> SensitiveSysFields =
            new HashSet<string>(StringComparer.OrdinalIgnoreCase)
            {
                "owner"
            };

        /// <summary>
        /// Parses the JSON, removes sensitive fields from every <c>sys</c> / <c>sys.version</c>,
        /// and returns re-serialised JSON. Returns the input unchanged if it is null/empty.
        /// </summary>
        public static string StripVersionFields(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                return json;
            }

            var token = JToken.Parse(json);
            Strip(token);
            return token.ToString(Formatting.None);
        }

        private static void Strip(JToken token)
        {
            if (token is JObject obj)
            {
                // Strict: only act when this object has a "sys" child.
                // i.e. exactly sys.* / sys.version.* — nothing else, at any nesting depth.
                if (obj["sys"] is JObject sys)
                {
                    // Remove sensitive fields directly under sys (e.g. sys.owner).
                    foreach (var prop in sys.Properties()
                                          .Where(p => SensitiveSysFields.Contains(p.Name))
                                          .ToList())
                    {
                        sys.Remove(prop.Name);
                    }

                    // Remove sensitive fields under sys.version.
                    if (sys["version"] is JObject version)
                    {
                        foreach (var prop in version.Properties()
                                                    .Where(p => SensitiveVersionFields.Contains(p.Name))
                                                    .ToList())
                        {
                            version.Remove(prop.Name);
                        }
                    }
                }

                // Recurse so nested entries (entry, moreInformation, arrays of entries, etc.)
                // each get their own sys / sys.version cleaned.
                foreach (var prop in obj.Properties())
                {
                    Strip(prop.Value);
                }
            }
            else if (token is JArray arr)
            {
                foreach (var item in arr)
                {
                    Strip(item);
                }
            }
        }
    }
}
