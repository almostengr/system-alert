using Microsoft.AspNetCore.Mvc;

namespace Almostengr.SystemAlert.ViewComponents;

public sealed class AlertMessageViewComponent : ViewComponent
{
    public IViewComponentResult Invoke()
    {
        return View();
    }
}