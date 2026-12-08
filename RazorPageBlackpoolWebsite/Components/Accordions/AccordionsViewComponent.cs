using Content.Modelling.Models.Templates;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Mvc;
using RazorPageBlackpoolWebsite.Core.Models.ViewModels;
using Zengenti.Contensis.Delivery;
using Content.Modelling.Models.Accordions;
using RazorPageBlackpoolWebsite.Components.Extensions;

namespace RazorPageBlackpoolWebsite.Components.Accordions
{
    public class AccordionsViewComponent : ViewComponent
    {
        private readonly ContensisClient _contensisClient;
        private readonly ILogger<AccordionsViewComponent> _logger;

        public AccordionsViewComponent(
            ContensisClient contensisClient,
            ILogger<AccordionsViewComponent> logger)
        {
            _contensisClient = contensisClient;
            _logger = logger;
        }

        public IViewComponentResult Invoke(BGServiceLandingAccordion? model = null)
        {
            _logger.LogDebug("[Accordions] Invoke start");

            // Try to get model from parameter first
            if (model == null)
            {
                model = ViewData["Model"] as BGServiceLandingAccordion;

                if (model == null && ViewBag.Model is BGServiceLandingAccordion viewBagModel)
                {
                    model = viewBagModel;
                }
            }

            if (model == null)
            {
                model = ViewContext.ViewData.Model as BGServiceLandingAccordion;
            }

            if (model == null)
            {
                _logger.LogWarning("[Accordions] model is null — cannot render. Returning empty view model.");
                var emptyVm = new AccordionViewModels { Entries = new List<object>() };
                return View(ViewComponentExtensions.GetViewPath("Accordions"), emptyVm);
            }

            _logger.LogDebug("[Accordions] model type: {Type}", model.GetType().FullName);

            // Resolve entries from Contensis
            List<object> resolvedEntries;
            try
            {
                resolvedEntries = model.GetResolvedEntries(
                    _contensisClient,
                    versionStatus: 1,
                    languageCode: null);

                _logger.LogDebug(
                    "[Accordions] GetResolvedEntries returned: {Count} entries",
                    resolvedEntries?.Count ?? -1);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Accordions] GetResolvedEntries threw");
                resolvedEntries = new List<object>();
            }

            var viewModel = new AccordionViewModels
            {
                Entries = resolvedEntries
            };

            // Resolve view path
            string viewPath;
            try
            {
                viewPath = ViewComponentExtensions.GetViewPath("Accordions");
                _logger.LogDebug("[Accordions] view path resolved to: {ViewPath}", viewPath);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "[Accordions] GetViewPath threw");
                viewPath = "~/Views/Shared/Components/Accordions/Default.cshtml";
            }

            return View(viewPath, viewModel);
        }
    }


}