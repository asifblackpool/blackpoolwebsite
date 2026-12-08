using Content.Modelling.Constants;
using Content.Modelling.Models.Components;
using Content.Modelling.Models.GenericTypes;
using Content.Modelling.Helpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Interfaces;
using RazorPageBlackpoolWebsite.Helpers.Interfaces;
using RazorPageBlackpoolWebsite.Helpers.Renderers;
using RazorPageBlackpoolWebsite.Helpers.Wrappers;

namespace RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Handlers
{
    public class AccordionWithImagesHandler : IContentHandler
    {
        private readonly IGovUkAccordionWithImagesRenderer _accordionRenderer;

        public AccordionWithImagesHandler(IGovUkAccordionWithImagesRenderer accordionRenderer)
        {
            _accordionRenderer = accordionRenderer;
        }

        string IContentHandler.ContentType => throw new NotImplementedException();

        public bool CanHandle(string className)
        {
            return className == typeof(AccordionContentWithImages).Name;
        }

        public async Task<IHtmlContent> HandleAsync(SerialisedItem item)
        {
            var htmlContent = new HtmlContentBuilder();

            if (!CanHandle(item?.ClassName) || string.IsNullOrWhiteSpace(item?.Content))
            {
                return htmlContent;
            }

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
                // Parse and deserialize
                var content = item.Content.Trim();
                var jsonObject = JObject.Parse(content);
                var accordionArray = jsonObject[ComponentKeys.ACCORDION_CONTENT_IMAGES];

                if (accordionArray == null)
                    return HtmlString.Empty;

                var allItems = accordionArray.ToObject<List<AccordionContentWithImages>>();

                if (allItems == null || !allItems.Any())
                    return HtmlString.Empty;

                // Render and return directly
                return _accordionRenderer.RenderGovUkAccordion(string.Empty, allItems);
            }
            catch (JsonException)
            {
                JsonDiagnostics.Report("AccordionWithImagesHandler", item.Content);
                return HtmlString.Empty;
            }
            catch (Exception ex)
            {
                // Log the error properly
                Console.WriteLine($"AccordionWithImagesHandler error: {ex.Message}");
                return HtmlString.Empty;
            }
        }
    }
}