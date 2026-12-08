using Content.Modelling.Models.GenericTypes;
using Content.Modelling.Models.Components;
using Content.Modelling.Helpers;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Interfaces;
using RazorPageBlackpoolWebsite.Helpers.Renderers.Components;
using RazorPageBlackpoolWebsite.Helpers.Wrappers;
using System.Text.Encodings.Web;
using Zengenti.Contensis.Delivery;

namespace RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Handlers
{
    public class ServiceMessageHandler : IContentHandler
    {
        private readonly ISerializationHelper _serializer;
        private readonly ViewComponentRenderer _renderer;

        public ServiceMessageHandler(ViewComponentRenderer renderer, ISerializationHelper serializer)
        {
            _renderer = renderer;
            _serializer = serializer;
        }

        public string ContentType => "ServiceMessage";

        public bool CanHandle(string className) => className == typeof(ServiceMessage).Name;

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
                var content = await _serializer.DeserializeAsync<ServiceMessage>(item);
                string temp = await _renderer.RenderAsync(ContentType, content);
                htmlContent.AppendHtml(temp);
            }
            catch (JsonException)
            {
                JsonDiagnostics.Report("ServiceMessageHandler", item.Content);
            }
            catch (Exception ex)
            {
                htmlContent.AppendHtml($"<!-- Error processing Service Message Handler: {ex.Message} -->");
            }

            return htmlContent;
        }
    }
}