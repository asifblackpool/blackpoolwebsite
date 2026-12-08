using Content.Modelling.Models.Accordions;
using Content.Modelling.Models.GenericTypes;
using Content.Modelling.Helpers;
using Microsoft.AspNetCore.Html;
using Newtonsoft.Json;
using RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Interfaces;
using RazorPageBlackpoolWebsite.Helpers.Interfaces;
using RazorPageBlackpoolWebsite.Helpers.Wrappers;

namespace RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Handlers
{
    public class AccordionHandler : IContentHandler
    {
        private readonly ISerializationHelper _serializer;
        private readonly IGovUkAccordionRenderer _accordionRenderer;

        public AccordionHandler(ISerializationHelper serializer, IGovUkAccordionRenderer accordionRenderer)
        {
            _serializer = serializer;
            _accordionRenderer = accordionRenderer;
        }

        string IContentHandler.ContentType => throw new NotImplementedException();

        public bool CanHandle(string className) => className == typeof(Accordion).Name;

        public async Task<IHtmlContent> HandleAsync(SerialisedItem item)
        {
            var htmlContent = new HtmlContentBuilder();

            if (string.IsNullOrWhiteSpace(item?.Content))
                return htmlContent;

            // Guard: reject anything that doesn't start like a JSON value.
            var first = item.Content.TrimStart()[0];
            if (first != '{' && first != '[' && first != '"'
                && first != 't' && first != 'f' && first != 'n'
                && first != '-' && !char.IsDigit(first))
            {
                return htmlContent;
            }

            try
            {
                // Deserialize the accordion content
                var accordion = await _serializer.DeserializeAsync<Accordion>(item);

                if (accordion != null)
                {
                    // Get accordion content items
                    var accordionList = accordion.GetSerialisedContent();
                    var accordionName = accordion.AccordionName ?? string.Empty;

                    // Render the accordion

                    var renderedAccordion = _accordionRenderer.RenderGovUkAccordion(accordionName, accordionList);
                    htmlContent.AppendHtml(renderedAccordion);
                }
            }
            catch (JsonException)
            {
                JsonDiagnostics.Report("AccordionHandler", item.Content);
            }
            catch (Exception ex)
            {
                htmlContent.AppendHtml($"<!-- Error processing Accordion Handler: {ex.Message} -->");
            }

            return htmlContent;
        }
    }
}