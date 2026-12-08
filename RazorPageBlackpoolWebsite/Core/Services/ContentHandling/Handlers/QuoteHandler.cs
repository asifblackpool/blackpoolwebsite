using Content.Modelling.Models.Canvas.Quote;
using Content.Modelling.Models.Canvas.Tables;
using Content.Modelling.Models.GenericTypes;
using Content.Modelling.Helpers;
using Microsoft.AspNetCore.Html;
using Newtonsoft.Json;
using RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Interfaces;
using RazorPageBlackpoolWebsite.Helpers.Wrappers;

namespace RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Handlers
{
    public class QuoteHandler : IContentHandler
    {
        private readonly ISerializationHelper _serializer;

        public QuoteHandler(ISerializationHelper serializer)
        {
            _serializer = serializer;
        }

        string IContentHandler.ContentType => throw new NotImplementedException();

        public bool CanHandle(string className)
        {
            var expected = typeof(Quote).Name;
            var result = className == expected;
            //System.Diagnostics.Debug.WriteLine(
            //   $">>> QuoteHandler.CanHandle: incoming=\"{className}\" expected=\"{expected}\" match={result}");
            return result;
        }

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
                var quoteItem = await _serializer.DeserializeAsync<Quote>(item);

                if (quoteItem?.Value != null)
                {
                    // Wrap the quote in a <blockquote> for styling
                    htmlContent.AppendHtml("<blockquote class=\"quote\">");
                    htmlContent.AppendHtml(quoteItem.Value);
                    htmlContent.AppendHtml("</blockquote>");
                }
                else
                {
                    htmlContent.AppendHtml("<!-- Error: Quote content is null -->");
                }
            }
            catch (JsonException)
            {
                JsonDiagnostics.Report("QuoteHandler", item.Content);
            }
            catch (Exception ex)
            {
                htmlContent.AppendHtml($"<!-- Error processing Quote Handler: {ex.Message} -->");
            }

            return htmlContent;
        }
    }
}