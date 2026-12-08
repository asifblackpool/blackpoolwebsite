using Content.Modelling.Models.Components;
using Content.Modelling.Models.GenericTypes;
using Content.Modelling.Helpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Interfaces;
using RazorPageBlackpoolWebsite.Helpers.Interfaces;
using RazorPageBlackpoolWebsite.Helpers.Wrappers;

namespace RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Handlers
{
    public class PrivacyNoticesAccordionHandler : IContentHandler
    {
        private readonly ISerializationHelper _serializer;
        private readonly IPrivacyNoticesAccordionRenderer _renderer;

        public PrivacyNoticesAccordionHandler(
            ISerializationHelper serializer,
            IPrivacyNoticesAccordionRenderer renderer)
        {
            _serializer = serializer;
            _renderer = renderer;
        }

        string IContentHandler.ContentType => throw new NotImplementedException();

        public bool CanHandle(string className)
            => className == typeof(PrivacyNoticesAccordionComponent).Name;

        public Task<IHtmlContent> HandleAsync(SerialisedItem item)
        {
            throw new InvalidOperationException("PrivacyNoticesAccordionHandler requires ViewContext. " + "Ensure the Canvas view calls HandleAsync(item, ViewContext).");
        }

        public async Task<IHtmlContent> HandleAsync(SerialisedItem item, ViewContext viewContext)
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
                var model = await _serializer.DeserializeAsync<PrivacyNoticesAccordionComponent>(item);

                if (model == null
                    || string.IsNullOrWhiteSpace(model.Title)
                    || string.IsNullOrWhiteSpace(model.Label))
                {
                    return HtmlString.Empty;
                }

                return await _renderer.RenderAsync(model.Title, model.Label, viewContext);
            }
            catch (JsonException)
            {
                JsonDiagnostics.Report("PrivacyNoticesAccordionHandler", item.Content);
                return HtmlString.Empty;
            }
            catch
            {
                return HtmlString.Empty;
            }
        }
    }
}