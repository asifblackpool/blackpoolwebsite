using Content.Modelling.Constants;
using Content.Modelling.Models.Components;
using Content.Modelling.Models.GenericTypes;
using Content.Modelling.Helpers;
using Microsoft.AspNetCore.Html;
using Newtonsoft.Json;
using RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Interfaces;
using RazorPageBlackpoolWebsite.Helpers.Renderers.Components;
using RazorPageBlackpoolWebsite.Helpers.Wrappers;

namespace RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Handlers
{
    public class ImageGalleryNewHandler : IContentHandler
    {
        private readonly ISerializationHelper _serializer;
        private readonly ViewComponentRenderer _renderer;

        public ImageGalleryNewHandler(ViewComponentRenderer renderer, ISerializationHelper serializer)
        {
            _renderer = renderer;
            _serializer = serializer;
        }

        public string ContentType => ComponentKeys.IMAGE_GALLERY_NEW;

        public bool CanHandle(string className) => className == typeof(MultipleImages).Name;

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
                // Deserialize the quote content
                var content = await _serializer.DeserializeAsync<MultipleImages>(item);
                string temp = await _renderer.RenderAsync(ContentType, content);
                htmlContent.AppendHtml(temp);
            }
            catch (JsonException)
            {
                JsonDiagnostics.Report("ImageGalleryNewHandler", item.Content);
            }
            catch (Exception ex)
            {
                htmlContent.AppendHtml($"<!-- Error processing Image Gallery new Handler: {ex.Message} -->");
            }

            return htmlContent;
        }
    }
}