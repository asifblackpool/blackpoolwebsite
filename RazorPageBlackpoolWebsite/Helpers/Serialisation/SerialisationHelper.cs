using Content.Modelling.Models.Canvas.Lists;
using Content.Modelling.Models.GenericTypes;
using Content.Modelling.Helpers;
using Newtonsoft.Json;
using RazorPageBlackpoolWebsite.Helpers.Wrappers;

namespace RazorPageBlackpoolWebsite.Helpers.Serialisation
{
    public class SerializationHelper : ISerializationHelper
    {
        private static readonly JsonSerializerSettings Settings = new()
        {
            Converters = new List<JsonConverter>
            {
                new ValueConverter(),
                new FragmentConverter()
            },
            NullValueHandling = NullValueHandling.Ignore
        };

        public T? Deserialize<T>(SerialisedItem item)
        {
            var json = item?.Content;

            if (!LooksLikeJson(json))
                return default;

            try
            {
                return JsonConvert.DeserializeObject<T>(json!, Settings);
            }
            catch (JsonException)
            {
                JsonDiagnostics.Report($"SerializationHelper.Deserialize<{typeof(T).Name}>", json!);
                return default;
            }
        }

        public Task<T?> DeserializeAsync<T>(SerialisedItem item)
        {
            var json = item?.Content;

            if (!LooksLikeJson(json))
                return Task.FromResult<T?>(default);

            try
            {
                var result = JsonConvert.DeserializeObject<T>(json!, Settings);
                return Task.FromResult(result);
            }
            catch (JsonException)
            {
                JsonDiagnostics.Report($"SerializationHelper.DeserializeAsync<{typeof(T).Name}>", json!);
                return Task.FromResult<T?>(default);
            }
        }

        private static bool LooksLikeJson(string? json)
        {
            if (string.IsNullOrWhiteSpace(json))
                return false;

            var first = json.TrimStart()[0];
            return first == '{' || first == '['
                || first == '"' || first == 't'
                || first == 'f' || first == 'n'
                || first == '-' || char.IsDigit(first);
        }
    }
}