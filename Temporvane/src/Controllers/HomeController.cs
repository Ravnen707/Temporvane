using Microsoft.AspNetCore.Mvc;

namespace Temporvane.Controllers;

public class HomeController : Controller
{
    /// <summary>
    /// Redirects the original landing page URL to the countdown dashboard.
    /// </summary>
    /// <returns>The countdown dashboard redirect.</returns>
    public IActionResult Index()
    {
        return RedirectToAction(nameof(CountdownController.Index), "Countdown");
    }
}

