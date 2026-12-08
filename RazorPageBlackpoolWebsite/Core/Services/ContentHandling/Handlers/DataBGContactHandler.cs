using Content.Modelling.Models.GenericTypes;
using Content.Modelling.Models.Components;
using Content.Modelling.Helpers;
using Microsoft.AspNetCore.Html;
using Newtonsoft.Json;
using RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Interfaces;
using RazorPageBlackpoolWebsite.Helpers.Html;
using RazorPageBlackpoolWebsite.Helpers.Wrappers;
using Content.Modelling.Models.Data;
using RazorPageBlackpoolWebsite.Helpers;

namespace RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Handlers
{
    public class DataBGContactPanelHandler : IContentHandler
    {
        private readonly ISerializationHelper _serializer;

        public DataBGContactPanelHandler(ISerializationHelper serializer)
        {
            _serializer = serializer;
        }

        string IContentHandler.ContentType => throw new NotImplementedException();

        public bool CanHandle(string className) => className == typeof(DataBGContactPanel).Name;

        public async Task<IHtmlContent> HandleAsync(SerialisedItem item)
        {
            var htmlContent = new HtmlContentBuilder();

            if (item?.Content == null || string.IsNullOrWhiteSpace(item.Content))
            {
                htmlContent.AppendHtml("<!-- Error: Data BG Contact content is empty -->");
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
                // Deserialize the quote content
                var dataBGContact = await _serializer.DeserializeAsync<DataBGContactPanel>(item);

                if (dataBGContact != null)
                {
                    ServiceContact sc = new ServiceContact();
                    sc.ServiceName = dataBGContact.ServiceName;
                    sc.Telephone1 = dataBGContact.PhoneNumber11;
                    sc.Telephone2 = dataBGContact.PhoneNumber1;
                    sc.Telephone3 = dataBGContact.PhoneNumber2;
                    sc.Address = dataBGContact.Address;
                    sc.EmailAddress = dataBGContact.EmailAddress;
                    sc.Notes = dataBGContact.Notes;

                    // Use the sidebar display (your current implementation)
                    htmlContent.AppendServiceContact(sc, ServiceContactHelper.SidebarOptions);
                }
                else
                {
                    htmlContent.AppendHtml("<!-- Error: Data BG Contact is null -->");
                }
            }
            catch (JsonException)
            {
                JsonDiagnostics.Report("DataBGContactPanelHandler", item.Content);
            }
            catch (Exception ex)
            {
                htmlContent.AppendHtml($"<!-- Error processing Data BG Contact Handler: {ex.Message} -->");
            }

            return htmlContent;
        }
    }
}