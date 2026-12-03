
using Microsoft.AspNetCore.Html;
using Microsoft.AspNetCore.Mvc.Rendering;
using Content.Modelling.Models.Components;
using System.Text.Encodings.Web;
using RazorPageBlackpoolWebsite.Helpers.Interfaces;

namespace RazorPageBlackpoolWebsite.Helpers.Renderers
{
    public class GovUkAccordionWithCtaButtonRenderer : IGovUkAccordionWithCtaButtonRenderer
    {
        private readonly IHtmlHelper _htmlHelper;
        private readonly HtmlEncoder _htmlEncoder;
        private readonly ILogger<GovUkAccordionWithCtaButtonRenderer> _logger;

        public GovUkAccordionWithCtaButtonRenderer(IHtmlHelper htmlHelper,HtmlEncoder htmlEncoder,ILogger<GovUkAccordionWithCtaButtonRenderer> logger)
        {
            _htmlHelper = htmlHelper;
            _htmlEncoder = htmlEncoder;
            _logger = logger;
        }

        public IHtmlContent RenderGovUkAccordion(string accordionTitle,List<AccordionWithCTAContent> items,GovUkAccordionOptions? options = null)
        {
            if (items == null || !items.Any())
            {
                _logger.LogWarning("No accordion items provided for rendering");
                return HtmlString.Empty;
            }

            options ??= new GovUkAccordionOptions();

            // Create the container with your exact string format
            var containerDiv = new TagBuilder("div");
            containerDiv.AddCssClass("govuk-accordion");
            containerDiv.Attributes["data-module"] = "govuk-accordion";
            containerDiv.Attributes["id"] = $"accordion-default-{SanitizeId(accordionTitle)}";

            // Add remember expanded if needed
            if (options.RememberExpandedState)
            {
                containerDiv.Attributes["data-remember-expanded"] = "true";
            }

            // Add data-title attribute
            containerDiv.Attributes["data-title"] = _htmlEncoder.Encode(accordionTitle);

            // Render sections directly without extra method
            int counter = 1;
            foreach (var item in items)
            {
                var section = CreateAccordionSection(item, accordionTitle, counter);
                containerDiv.InnerHtml.AppendHtml(section);
                counter++;
            }

            return containerDiv;
        }

        private IHtmlContent CreateAccordionSection(AccordionWithCTAContent item,string accordionTitle,int counter)
        {
            var sectionDiv = new TagBuilder("div");
            sectionDiv.AddCssClass("govuk-accordion__section");

            // Header
            var headerDiv = new TagBuilder("div");
            headerDiv.AddCssClass("govuk-accordion__section-header");

            var heading = new TagBuilder("h2");
            heading.AddCssClass("govuk-accordion__section-heading");

            var buttonSpan = new TagBuilder("span");
            buttonSpan.AddCssClass("govuk-accordion__section-button");
            buttonSpan.Attributes["id"] = $"accordion-default-heading-{SanitizeId(accordionTitle)}-{counter}";
            buttonSpan.InnerHtml.Append(item.Title ?? $"Section {counter}");

            heading.InnerHtml.AppendHtml(buttonSpan);
            headerDiv.InnerHtml.AppendHtml(heading);
            sectionDiv.InnerHtml.AppendHtml(headerDiv);

            // Content
            var contentDiv = new TagBuilder("div");
            contentDiv.AddCssClass("govuk-accordion__section-content");
            contentDiv.Attributes["id"] = $"accordion-default-content-{counter}";

            var bodyDiv = new TagBuilder("div");
            bodyDiv.AddCssClass("govuk-body");

            // Body content
            if (!string.IsNullOrEmpty(item.BodyContent))
            {
                bodyDiv.InnerHtml.AppendHtml(new HtmlString(item.BodyContent));
            }

            // CTA Button
            if (item.CtaAccordionButton != null)
            {
                bodyDiv.InnerHtml.AppendHtml(new HtmlString("<br />"));

                var anchor = new TagBuilder("a");
                anchor.AddCssClass("cta-link-button");
                anchor.AddCssClass("accessibility-tab");

                var url = item.CtaAccordionButton.Url;

                // The URL may already be HTML-encoded upstream (e.g. &amp; from Contensis rich text).
                // Decode once so the JS string contains the raw URL (& not &amp;).
                url = System.Net.WebUtility.HtmlDecode(url);

                // Serialize as a JSON string literal -> safely escaped for JS ("..." with quotes,
                // escapes backslashes/quotes/control chars, leaves & and ' alone).
                var jsUrlLiteral = System.Text.Json.JsonSerializer.Serialize(url);

                anchor.Attributes["onclick"] = $"window.location.href={jsUrlLiteral};";
                anchor.InnerHtml.Append(_htmlEncoder.Encode(item.CtaAccordionButton.Text));

                bodyDiv.InnerHtml.AppendHtml(anchor);
            }

            contentDiv.InnerHtml.AppendHtml(bodyDiv);
            sectionDiv.InnerHtml.AppendHtml(contentDiv);

            return sectionDiv;
        }

        private string SanitizeId(string input)
        {
            if (string.IsNullOrEmpty(input))
                return "default";

            // Remove spaces and special characters for ID safety
            // Keep it simple and consistent with your existing patterns
            return System.Text.RegularExpressions.Regex.Replace(
                input.ToLowerInvariant(),
                @"[^a-z0-9\-]",
                "-"
            ).Trim('-');
        }

    }
}