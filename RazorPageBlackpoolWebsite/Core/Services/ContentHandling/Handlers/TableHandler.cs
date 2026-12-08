using Content.Modelling.Models.Canvas.Helpers;
using Content.Modelling.Models.Canvas.Tables;
using Content.Modelling.Models.GenericTypes;
using Content.Modelling.Helpers;
using Microsoft.AspNetCore.Html;
using Newtonsoft.Json;
using RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Interfaces;
using RazorPageBlackpoolWebsite.Helpers.Interfaces;
using RazorPageBlackpoolWebsite.Helpers.Wrappers;
using System.Net;

namespace RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Handlers
{
    public class TableHandler : IContentHandler
    {
        private readonly ISerializationHelper _serializer;
        private readonly ITableHelper _tableHelper;

        public TableHandler(ISerializationHelper serializer, ITableHelper tableHelper)
        {
            _serializer = serializer;
            _tableHelper = tableHelper;
        }

        string IContentHandler.ContentType => throw new NotImplementedException();

        public bool CanHandle(string className) => className == typeof(Table).Name;

        public async Task<IHtmlContent> HandleAsync(SerialisedItem item)
        {
            var htmlContent = new HtmlContentBuilder();

            if (string.IsNullOrWhiteSpace(item.Content))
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
                // Configure JSON serializer settings
                var settings = new JsonSerializerSettings
                {
                    MetadataPropertyHandling = MetadataPropertyHandling.Ignore,
                    MissingMemberHandling = MissingMemberHandling.Ignore,
                    Converters = { new TableComponentConverter() }
                };

                // Deserialize the table content
                var table = await Task.Run(() =>
                    JsonConvert.DeserializeObject<Table>(item.Content, settings));

                if (table != null)
                {
                    // Build and append the table HTML
                    var tableHtml = _tableHelper.BuildHtmlTable(table);
                    if (tableHtml != null)
                    {
                        string? temp = tableHtml.ToString(); // still nullable
                        string decodedHtml = WebUtility.HtmlDecode(temp ?? string.Empty);
                        htmlContent.AppendHtml(decodedHtml);
                    }
                }
            }
            catch (JsonException)
            {
                JsonDiagnostics.Report("TableHandler", item.Content);
            }
            catch (Exception ex)
            {
                htmlContent.AppendHtml($"<!-- Error processing Table handler: {ex.Message} -->");
            }

            return htmlContent;
        }
    }
}