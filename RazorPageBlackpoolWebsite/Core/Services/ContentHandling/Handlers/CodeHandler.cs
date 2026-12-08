using Content.Modelling.Models.Canvas.Code;
using Content.Modelling.Models.GenericTypes;
using Content.Modelling.Helpers;
using Microsoft.AspNetCore.Html;
using Newtonsoft.Json;
using RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Interfaces;
using RazorPageBlackpoolWebsite.Helpers;
using RazorPageBlackpoolWebsite.Helpers.Wrappers;

namespace RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Handlers
{
    public class CodeHandler : IContentHandler
    {
        private readonly ISerializationHelper _serializer;

        public CodeHandler(ISerializationHelper serializer)
        {
            _serializer = serializer;
        }

        string IContentHandler.ContentType => throw new NotImplementedException();

        public bool CanHandle(string className) => className == typeof(Code).Name;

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
                // Deserialize the code content
                var codeItem = await _serializer.DeserializeAsync<Code>(item);

                if (codeItem?.Value?.Code != null)
                {
                    var code = codeItem.Value.Code.Trim();
                    var urlType = UrlTypeHelper.GetUrlType(code);

                    switch (urlType)
                    {
                        case UrlTypeHelper.UrlType.GoogleMaps:
                            var embedCode = UrlTypeHelper.GetGoogleMapsEmbedCode(code);
                            htmlContent.AppendHtml(embedCode);
                            break;

                        case UrlTypeHelper.UrlType.YouTube:
                        case UrlTypeHelper.UrlType.Vimeo:
                            var videoEmbed = UrlTypeHelper.GetEmbedCode(code);
                            htmlContent.AppendHtml($"<div class=\"video-container\">{videoEmbed}</div>");
                            break;

                        case UrlTypeHelper.UrlType.Image:
                            htmlContent.AppendHtml($"<img src=\"{code}\" alt=\"\" class=\"embedded-image\" />");
                            break;

                        case UrlTypeHelper.UrlType.PDF:
                            htmlContent.AppendHtml($"<a href=\"{code}\" target=\"_blank\" class=\"pdf-link\">View PDF</a>");
                            break;

                        default:
                            // For unknown or non-embedable URLs, just display as link
                            htmlContent.AppendHtml(code);
                            break;
                    }

                    // Add line breaks after the code block
                    htmlContent.AppendHtml("<br /><br />");
                }

                if (codeItem?.Value?.Code == null)
                {
                    htmlContent.AppendHtml($"<!-- Error item is null -->");
                }
            }
            catch (JsonException)
            {
                JsonDiagnostics.Report("CodeHandler", item.Content);
            }
            catch (Exception ex)
            {
                htmlContent.AppendHtml($"<!-- Error processing Code Handler: {ex.Message} -->");
            }

            return htmlContent;
        }
    }
}