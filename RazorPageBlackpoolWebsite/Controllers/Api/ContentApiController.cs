using System.Text.RegularExpressions;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Zengenti.Contensis.Delivery;
using Zengenti.Data;

namespace RazorPageBlackpoolWebsite.Controllers.Api
{
    /// <summary>
    /// Generic Contensis content API (ASP.NET Core).
    ///   GET /custom/api/content/{contentTypeId}/entries
    ///   GET /custom/api/content/{contentTypeId}/entries?versionStatus=latest
    ///   GET /custom/api/content/safeAndSecure/entries?page=1&pageSize=12
    ///   GET /custom/api/content/safeAndSecure/entries?town=blackpool&category=drainage
    ///   GET /custom/api/content/safeAndSecure/entries?search=plumber
    ///   GET /custom/api/content/safeAndSecure/entries?sort=business;asc
    /// </summary>
    [ApiController]
    [Route("bespoke/api/content")]
    public class ContentApiController : ControllerBase
    {
        private const int MaxFetchAll = 10000;

        private static readonly Dictionary<string, string> TownAliases =
            new(StringComparer.OrdinalIgnoreCase)
            {
                ["Thonton-Cleveleys"] = "Thornton-Cleveleys",
                ["Thormto-Cleveleys"] = "Thornton-Cleveleys",
                ["Thornto  Cleveleys"] = "Thornton-Cleveleys",
                ["Thornto Cleveleys"] = "Thornton-Cleveleys",
            };

        [HttpGet("{contentTypeId:minlength(3)}/entries")]
        public async Task<IActionResult> Entries(
            string contentTypeId,
            string versionStatus = "published",
            int page = 1,
            int pageSize = 20,
            [FromQuery] string search = null,
            [FromQuery] string sort = null,
            [FromQuery] List<string> category = null,
            [FromQuery] List<string> subCategory = null,
            [FromQuery] List<string> town = null)
        {
            if (string.IsNullOrWhiteSpace(contentTypeId))
                return BadRequest("contentTypeId is required.");

            page = Math.Max(1, page);
            pageSize = Math.Min(Math.Max(1, pageSize), 100);

            var status = string.Equals(versionStatus, "latest", StringComparison.OrdinalIgnoreCase)
                ? VersionStatus.Latest
                : VersionStatus.Published;

            var client = ContensisClientFactory.CreateClient(
                isPreview: status == VersionStatus.Latest,
                QueryStringversionStatus: versionStatus);

            var fetchOptions = new EntryListOptions
            {
                ContentTypeId = contentTypeId,
                LinkDepth = 1,
                PageOptions = new PageOptions(0, MaxFetchAll)
            };

            var allPaged = await client.Entries.ListAsync<Entry>(fetchOptions);
            var all = (allPaged.Items ?? new List<Entry>())
                .Select(ToFlatItem)
                .ToList();

            var filters = new
            {
                category = Facet(all, "category"),
                subCategory = Facet(all, "subCategory"),
                town = Facet(all, "town")
            };

            // Free-text search — applied first, across multiple fields.
            if (!string.IsNullOrWhiteSpace(search))
            {
                var needle = search.Trim().ToLowerInvariant();

                all = all.Where(e =>
                {
                    string[] fields = new[]
                    {
                        e["business"]?.Value<string>(),
                        e["proprietor"]?.Value<string>(),
                        e["address1"]?.Value<string>(),
                        e["address2"]?.Value<string>(),
                        e["town"]?.Value<string>(),
                        e["postcode"]?.Value<string>()
                    };

                    foreach (var f in fields)
                    {
                        if (!string.IsNullOrEmpty(f) && f.ToLowerInvariant().Contains(needle))
                            return true;
                    }

                    if (e["category"] is JArray cats &&
                        cats.Any(c => (c.Value<string>() ?? "").ToLowerInvariant().Contains(needle)))
                        return true;

                    if (e["subCategory"] is JArray subs &&
                        subs.Any(s => (s.Value<string>() ?? "").ToLowerInvariant().Contains(needle)))
                        return true;

                    return false;
                }).ToList();
            }

            // Apply facet filters — case-insensitive.
            if (category != null && category.Count > 0)
            {
                var lower = new HashSet<string>(category.Select(c => c.ToLowerInvariant()));
                all = all.Where(e =>
                    e["category"] is JArray arr &&
                    arr.Any(v => lower.Contains((v.Value<string>() ?? "").ToLowerInvariant()))).ToList();
            }

            if (subCategory != null && subCategory.Count > 0)
            {
                var lower = new HashSet<string>(subCategory.Select(c => c.ToLowerInvariant()));
                all = all.Where(e =>
                    e["subCategory"] is JArray arr &&
                    arr.Any(v => lower.Contains((v.Value<string>() ?? "").ToLowerInvariant()))).ToList();
            }

            if (town != null && town.Count > 0)
            {
                var lower = new HashSet<string>(town.Select(c => c.ToLowerInvariant()));
                all = all.Where(e =>
                    lower.Contains((e["town"]?.Value<string>() ?? "").ToLowerInvariant())).ToList();
            }

            // Sort — e.g. "business;asc" or "business;desc".
            // Defaults to business A–Z when no valid sort is provided.
            all = ApplySort(all, sort);

            var totalFiltered = all.Count;
            var pagedItems = all
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var payload = new
            {
                contentTypeId,
                versionStatus = status.ToString().ToLowerInvariant(),
                page,
                pageSize,
                totalItems = totalFiltered,
                totalPages = (int)Math.Ceiling(totalFiltered / (double)pageSize),
                items = pagedItems,
                filters
            };

            return Ok(payload);
        }

        /// <summary>
        /// Sorts the items by the field/direction in `sort` ("field;asc" or "field;desc").
        /// Falls back to business A–Z when `sort` is empty or invalid.
        /// </summary>
        private static List<JObject> ApplySort(List<JObject> items, string sort)
        {
            var field = "business";
            var desc = false;

            if (!string.IsNullOrWhiteSpace(sort))
            {
                var parts = sort.Split(';');
                if (parts.Length == 2)
                {
                    var requestedField = parts[0].Trim();
                    var direction = parts[1].Trim().ToLowerInvariant();

                    // Whitelist: only allow sorting on known fields.
                    var allowed = new[] { "business", "proprietor", "town", "postcode" };
                    if (allowed.Contains(requestedField, StringComparer.OrdinalIgnoreCase))
                    {
                        field = requestedField;
                        desc = direction == "desc";
                    }
                }
            }

            return desc
                ? items.OrderByDescending(e => (e[field]?.Value<string>() ?? ""), StringComparer.OrdinalIgnoreCase).ToList()
                : items.OrderBy(e => (e[field]?.Value<string>() ?? ""), StringComparer.OrdinalIgnoreCase).ToList();
        }

        private static List<object> Facet(List<JObject> items, string field)
        {
            var counts = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            var labels = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var item in items)
            {
                var token = item[field];

                if (token is JArray arr)
                {
                    foreach (var v in arr)
                    {
                        var s = v?.Value<string>();
                        if (string.IsNullOrWhiteSpace(s)) continue;

                        counts[s] = counts.TryGetValue(s, out var c) ? c + 1 : 1;
                        if (!labels.ContainsKey(s)) labels[s] = s;
                    }
                }
                else if (token is JValue jv && jv.Value != null)
                {
                    var s = jv.Value.ToString();
                    if (string.IsNullOrWhiteSpace(s)) continue;

                    counts[s] = counts.TryGetValue(s, out var c) ? c + 1 : 1;
                    if (!labels.ContainsKey(s)) labels[s] = s;
                }
            }

            return counts
                .OrderByDescending(kv => kv.Value)
                .ThenBy(kv => labels[kv.Key], StringComparer.OrdinalIgnoreCase)
                .Select(kv => (object)new
                {
                    value = kv.Key.ToLowerInvariant(),
                    label = labels[kv.Key],
                    count = kv.Value
                })
                .ToList();
        }

        private static JObject ToFlatItem(Entry e)
        {
            var settings = new JsonSerializerSettings
            {
                ReferenceLoopHandling = ReferenceLoopHandling.Ignore,
                NullValueHandling = NullValueHandling.Ignore
            };

            var jobj = JObject.FromObject(e, JsonSerializer.Create(settings));
            StripAuditFields(jobj);
            NormaliseTownField(jobj);
            return jobj;
        }

        private static void NormaliseTownField(JObject item)
        {
            var token = item["town"];
            if (token == null || token.Type != JTokenType.String) return;

            var town = token.Value<string>();
            if (string.IsNullOrWhiteSpace(town)) return;

            item["town"] = NormaliseTown(town);
        }

        private static string NormaliseTown(string town)
        {
            town = Regex.Replace(town.Trim(), @"\s+", " ");

            if (TownAliases.TryGetValue(town, out var canonical))
                return canonical;

            return town;
        }

        private static void StripAuditFields(JToken token)
        {
            if (token is JObject obj)
            {
                if (obj["sys"] is JObject sys)
                {
                    sys.Remove("owner");

                    if (sys["version"] is JObject version)
                    {
                        version.Remove("createdBy");
                        version.Remove("modifiedBy");
                        version.Remove("publishedBy");
                        version.Remove("deletedBy");
                        version.Remove("archivedBy");
                        version.Remove("created");
                        version.Remove("modified");
                        version.Remove("published");
                        version.Remove("deleted");
                        version.Remove("archived");
                    }
                }

                foreach (var prop in obj.Properties())
                    StripAuditFields(prop.Value);
            }
            else if (token is JArray arr)
            {
                foreach (var item in arr)
                    StripAuditFields(item);
            }
        }
    }
}