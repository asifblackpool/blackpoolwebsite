using Content.Modelling.Models.Components;
using Microsoft.AspNetCore.Mvc;
using RazorPageBlackpoolWebsite.Components.Extensions;

namespace RazorPageBlackpoolWebsite.ViewComponents
{
    public class SafeAndSecureViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(SafeAndSecureComponent model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Title))
                return Content(string.Empty);

            return View(ViewComponentExtensions.GetViewPath("SafeAndSecure"), model);
        }
    }
}