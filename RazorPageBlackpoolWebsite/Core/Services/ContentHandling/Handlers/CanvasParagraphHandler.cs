using Content.Modelling.Helpers;
using Content.Modelling.Models.Canvas.Images;
using Content.Modelling.Models.Canvas.Paragraphs;
using Content.Modelling.Models.GenericTypes;
using Microsoft.AspNetCore.Html;
using Newtonsoft.Json;
using RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Interfaces;
using RazorPageBlackpoolWebsite.Core.Services.ContentProcessing.Interfaces;
using RazorPageBlackpoolWebsite.Helpers.Serialisation;
using RazorPageBlackpoolWebsite.Helpers.Wrappers;

namespace RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Handlers
{
    public class CanvasParagraphHandler : IContentHandler
    {
        private readonly ISerializationHelper _serializer;
        private readonly ITextProcessor _textProcessor;

        public CanvasParagraphHandler(ISerializationHelper serializer, ITextProcessor textProcessor)
        {
            _serializer = serializer;
            _textProcessor = textProcessor;
        }

        string IContentHandler.ContentType => throw new NotImplementedException();

        public bool CanHandle(string className) => className == typeof(CanvasParagraph).Name;

        public async Task<IHtmlContent> HandleAsync(SerialisedItem item)
        {
            if (string.IsNullOrWhiteSpace(item?.Content))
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
                var objItem = await _serializer.DeserializeAsync<CanvasParagraph>(item);

                if (objItem != null)
                {
                    var processedText = await _textProcessor.ProcessAsync(objItem?.Value);
                    if (objItem?.Properties != null && objItem.Properties.ParagraphType == "lead")
                    {
                        return new HtmlString($"<p class=\"shade-black lead-paragraph\">{processedText}</p>");
                    }
                    else
                    {
                        return new HtmlString($"<p class=\"shade-black\">{processedText}</p>");
                    }
                }

                return new HtmlString(string.Empty);
            }
            catch (JsonException)
            {
                JsonDiagnostics.Report("CanvasParagraphHandler", item.Content);
                return new HtmlString(string.Empty);
            }
            catch
            {
                return new HtmlString(string.Empty);
            }
        }
    }
}