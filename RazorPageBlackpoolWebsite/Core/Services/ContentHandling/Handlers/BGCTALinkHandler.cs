using Content.Modelling.Models.GenericTypes;
using Content.Modelling.Models.Components.Data;
using Content.Modelling.Helpers;
using Microsoft.AspNetCore.Html;
using Newtonsoft.Json;
using RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Interfaces;
using RazorPageBlackpoolWebsite.Helpers.Interfaces;

namespace RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Handlers
{
    public class BGCTALinkHandler : IContentHandler
    {
        private readonly IBgCtaLinkRenderer _ctaRenderer;

        public BGCTALinkHandler(IBgCtaLinkRenderer ctaRenderer)
        {
            _ctaRenderer = ctaRenderer;
        }

        string IContentHandler.ContentType => throw new NotImplementedException();

        public bool CanHandle(string className)
        {
            return className == typeof(BGCTALink).Name;
        }

        public async Task<IHtmlContent> HandleAsync(SerialisedItem item)
        {
            if (string.IsNullOrWhiteSpace(item?.Content))
                return HtmlString.Empty;

            // Guard: reject anything that doesn't start like a JSON value.
            var first = item.Content.TrimStart()[0];
            if (first != '{' && first != '[' && first != '"'
                && first != 't' && first != 'f' && first != 'n'
                && first != '-' && !char.IsDigit(first))
            {
                return HtmlString.Empty;
            }

            try
            {
                var result = JsonConvert.DeserializeObject<BGCTALink>(item.Content);
                if (result == null)
                    return HtmlString.Empty;

                return await _ctaRenderer.RenderBgCtaButtonAsync(result, "standard-link-button");
            }
            catch (JsonException)
            {
                JsonDiagnostics.Report("BGCTALinkHandler", item.Content);
                return HtmlString.Empty;
            }
            catch (Exception ex)
            {
                return new HtmlString($"<!-- Error processing BGCTALink: {ex.Message} -->");
            }
        }
    }
}