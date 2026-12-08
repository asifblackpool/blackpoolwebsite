using Microsoft.AspNetCore.Html;
using Content.Modelling.Models.Canvas.Headers;
using Content.Modelling.Models.GenericTypes;
using Content.Modelling.Helpers;

using Newtonsoft.Json;
using Content.Modelling.Models.Canvas.Helpers;
using RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Interfaces;

namespace RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Handlers
{
    // Services/ContentHandling/Handlers/HeadingComponentHandler.cs
    public class HeadingComponentHandler : IContentHandler
    {
        private readonly JsonSerializerSettings _settings;

        public HeadingComponentHandler()
        {
            _settings = new JsonSerializerSettings
            {
                Converters = { new HeadingComponentConverter() }
            };
        }

        string IContentHandler.ContentType => throw new NotImplementedException();

        public bool CanHandle(string className)
            => className == typeof(HeadingComponent).Name;

        public async Task<IHtmlContent> HandleAsync(SerialisedItem item)
        {
            await Task.Yield(); // Ensure async context

            if (string.IsNullOrEmpty(item.Content))
                return new HtmlString(string.Empty);

            // Guard: reject anything that doesn't start like a JSON value.
            var first = item.Content.TrimStart()[0];
            if (first != '{' && first != '[' && first != '"'
                && first != 't' && first != 'f' && first != 'n'
                && first != '-' && !char.IsDigit(first))
            {
                return new HtmlString(string.Empty);
            }

            try
            {
                var objItem = JsonConvert.DeserializeObject<HeadingComponent>(item.Content, _settings);
                return new HtmlString(objItem?.ToHtml() ?? string.Empty);
            }
            catch (JsonException)
            {
                JsonDiagnostics.Report("HeadingComponentHandler", item.Content);
                return new HtmlString(string.Empty);
            }
            catch
            {
                // Any other failure — keep the existing graceful fallback.
                return new HtmlString(string.Empty);
            }
        }
    }
}