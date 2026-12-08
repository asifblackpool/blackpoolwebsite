using Content.Modelling.Models.Canvas.Helpers;
using Content.Modelling.Models.Canvas.Images.Base;
using Content.Modelling.Models.GenericTypes;
using Content.Modelling.Models.Canvas.Images;
using Content.Modelling.Helpers;
using Microsoft.AspNetCore.Html;
using Newtonsoft.Json;
using RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Interfaces;
using RazorPageBlackpoolWebsite.Helpers.Interfaces;


namespace RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Handlers
{
    public class RightAlignedImageHandler : IContentHandler
    {
        private readonly IImageHelper _imageHelper;

        public RightAlignedImageHandler(IImageHelper imageHelper)
        {
            _imageHelper = imageHelper;
        }

        string IContentHandler.ContentType => throw new NotImplementedException();

        public bool CanHandle(string className)
        {
            return className == typeof(RightAlignedImage).Name;
        }

        public async Task<IHtmlContent> HandleAsync(SerialisedItem item)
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
                await Task.Yield(); // Ensure async context
                var settings = new JsonSerializerSettings
                {
                    Converters = new List<JsonConverter> { new CmsImageConverter() },
                    NullValueHandling = NullValueHandling.Ignore
                };

                RightAlignedImage? result = JsonConvert.DeserializeObject<RightAlignedImage>(item.Content, settings);

                if (result?.Image?.Asset?.Sys?.Uri != null)
                {
                    string? tempUrl = _imageHelper.GetImageUrl(uri: result.Image.Asset.Sys.Uri);
                    if (!string.IsNullOrEmpty(tempUrl))
                    {
                        result.Image.Asset.Sys.Uri = tempUrl;
                    }
                }

                return result != null ? new HtmlString(result.ToHtml()) : HtmlString.Empty;
            }
            catch (JsonException)
            {
                JsonDiagnostics.Report("RightAlignedImageHandler", item.Content);
                return HtmlString.Empty;
            }
            catch (Exception ex)
            {
                // Log error here
                return new HtmlString($"<!-- Error processing RightAlignedImage: {ex.Message} -->");
            }
        }
    }
}