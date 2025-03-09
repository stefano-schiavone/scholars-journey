using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using ScholarsJourney.Presentation.Models;

namespace ScholarsJourney.Presentation.Controllers;
public class AccountController : Controller
{
    private readonly IAuthenticationService _authService;

    public AccountController(IAuthenticationService authService)
    {
        this._authService = authService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        // TODO: Implement
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.AuthenticateUserAsync(model.Email, model.Password);
        if (result.Success)
        {
            // Log in the user and redirect
            return RedirectToAction("Index", "Home");
        }
        else
        {
            // Show login failure message
            ModelState.AddModelError("", "Invalid login attempt.");
            return View(model);
        }
    }

    [HttpGet]
    public IActionResult Register()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        // Create a user in database
        var result = await _authService.CreateUserAsync(model.Name, model.LastName, model.Email, model.Password);
        HttpContext.Session.SetString("User", model.Email);
        return RedirectToAction("Index", "Home");
    }

    public IActionResult Logout()
    {
        HttpContext.Session.Remove("User");
        return RedirectToAction("Login");
    }
}
