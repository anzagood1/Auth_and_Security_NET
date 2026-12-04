using Microsoft.AspNetCore.Mvc;
using UserValidationApp.Web.Models;
using UserValidationApp.Web.Utils;
namespace UserValidationApp.Web.Controllers;

public class HomeController : Controller
{
    [HttpGet]
    public IActionResult Index() => View(new UserRegistrationViewModel());

        [HttpPost("submit")]
        [ValidateAntiForgeryToken]
        public IActionResult Submit(UserRegistrationViewModel model)
        {
            if (!ModelState.IsValid)
        {
        return View("Index", model);
        }

        if (InputValidator.ContainsDangerousInput(model.Username) ||
        InputValidator.ContainsDangerousInput(model.Email))
        {
        ModelState.AddModelError(
            "",
            "The submitted data contains invalid characters or scripts.");

        return View("Index", model);
        }

    // Save with EF Core
    return RedirectToAction(nameof(Index));
}
}