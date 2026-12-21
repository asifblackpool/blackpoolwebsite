using Content.Modelling.Constants;
using Content.Modelling.Helpers;
using Content.Modelling.Models.Components;
using Content.Modelling.Models.GenericTypes;
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Interfaces;
using RazorPageBlackpoolWebsite.Helpers.ContextView;

namespace RazorPageBlackpoolWebsite.Core.Services.ContentHandling.Handlers
{
    /// <summary>
    /// Handles the "safeAndSecure" canvas component.
    /// Renders it via the SafeAndSecure view component.
    ///
    /// Accepts either:
    ///   { "title": "..." }                              (bare component)
    ///   { "safeAndSecure": { "title": "..." } }          (wrapped single)
    ///   { "safeAndSecure": [ { "title": "..." }, ... ] } (wrapped array)
    /// </summary>
    public class SafeAndSecureHandler : IContentHandler
    {
        private const string ComponentName = "SafeAndSecure";
        private const string PayloadKey = "safeAndSecure";

        private readonly IViewComponentHelper _viewComponentHelper;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public SafeAndSecureHandler(
            IViewComponentHelper viewComponentHelper,
            IHttpContextAccessor httpContextAccessor)
        {
            _viewComponentHelper = viewComponentHelper;
            _httpContextAccessor = httpContextAccessor;
        }

        public string ContentType => ComponentKeys.SAFE_AND_SECURE;

        public bool CanHandle(string className)
        {
            if (string.IsNullOrWhiteSpace(className))
                return false;

            return className == ComponentKeys.SAFE_AND_SECURE
                || className == typeof(SafeAndSecureComponent).Name
                || className == ComponentName;
        }

        public async Task<IHtmlContent> HandleAsync(SerialisedItem item)
        {
            var htmlContent = new HtmlContentBuilder();

            // 1. Basic input validation — nothing to render.
            if (string.IsNullOrWhiteSpace(item?.Content))
                return htmlContent;

            var content = item.Content.TrimStart();

            // 2. Guard: content must look like a JSON value (object/array/string/bool/null/number).
            var first = content[0];
            if (first != '{' && first != '[' && first != '"' && first != 't' && first != 'f' && first != 'n'
                                                             && first != '-' && !char.IsDigit(first))
            {
                return htmlContent;
            }

            // 3. Limit payload size to avoid DoS via huge blobs.
            const int maxLength = 256 * 1024; // 256 KB
            if (content.Length > maxLength)
            {
                JsonDiagnostics.Report("SafeAndSecureHandler", "Payload exceeded maximum allowed length.");
                return htmlContent;
            }

            try
            {
                if (JToken.Parse(content) is not JObject json)
                    return htmlContent;

                // Try known wrapper keys first (batched/wrapped shape),
                // otherwise assume the root object IS the component (bare shape).
                var token = json[PayloadKey]
                         ?? json[ComponentName]
                         ?? json[ComponentKeys.SAFE_AND_SECURE];

                // Batched shape: { "safeAndSecure": [ {..}, {..} ] }
                if (token is JArray arr)
                {
                    foreach (var element in arr)
                    {
                        var elementComponent = element.ToObject<SafeAndSecureComponent>();
                        if (elementComponent == null)
                            continue;

                        elementComponent.Title = Sanitise(elementComponent.Title);

                        await RenderComponentAsync(htmlContent, elementComponent);
                    }

                    return htmlContent;
                }

                // Single-component shape: either wrapped ({ "safeAndSecure": {..} })
                // or bare ({ "title": "..." }) — both resolve to a JObject here.
                var component = (token ?? json).ToObject<SafeAndSecureComponent>();
                if (component == null)
                    return htmlContent;

                // 4. Sanitise/trim incoming fields (defence in depth; views should still encode).
                component.Title = Sanitise(component.Title);

                await RenderComponentAsync(htmlContent, component);
            }
            catch (JsonException)
            {
                // Malformed JSON — report for diagnostics, render nothing.
                JsonDiagnostics.Report("SafeAndSecureHandler", item.Content);
            }
            catch (Exception ex)
            {
                // Never leak raw exception detail to the client.
                // Log a generic comment for developers, but sanitise the message.
                htmlContent.AppendHtml(
                    $"<!-- Error processing the SafeAndSecure Handler: {System.Net.WebUtility.HtmlEncode(ex.GetType().Name)} -->");
            }

            return htmlContent;
        }

        private async Task RenderComponentAsync(IHtmlContentBuilder htmlContent, SafeAndSecureComponent component)
        {
            ViewContextHelper.EnsureViewContext(_viewComponentHelper, _httpContextAccessor);

            var result = await _viewComponentHelper.InvokeAsync(ComponentName, new
            {
                model = component
            });

            htmlContent.AppendHtml(result);
        }

        private static string? Sanitise(string? value)
        {
            if (string.IsNullOrWhiteSpace(value))
                return null;

            // Trim control characters and overly long strings.
            var cleaned = new string(value.Where(c => !char.IsControl(c) || c == '\n' || c == '\r' || c == '\t').ToArray());
            cleaned = cleaned.Trim();

            const int maxLen = 500;
            return cleaned.Length > maxLen ? cleaned[..maxLen] : cleaned;
        }
    }
}