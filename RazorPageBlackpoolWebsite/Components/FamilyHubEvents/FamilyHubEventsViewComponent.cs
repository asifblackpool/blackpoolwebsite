using Microsoft.AspNetCore.Mvc;
using RazorPageBlackpoolWebsite.Components.Extensions;

namespace RazorPageBlackpoolWebsite.ViewComponents
{
    public class FamilyHubEventsViewComponent : ViewComponent
    {
        public IViewComponentResult Invoke(Content.Modelling.Models.Components.FamilyHubEventsComponent model)
        {
            if (model == null || string.IsNullOrWhiteSpace(model.Title))
                return Content(string.Empty);

            return View(ViewComponentExtensions.GetViewPath("FamilyHubEvents"), model);
        }
    }
}
