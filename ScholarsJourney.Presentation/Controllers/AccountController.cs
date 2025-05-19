using Microsoft.AspNetCore.Mvc;
using ScholarsJourney.Presentation.Models;

namespace ScholarsJourney.Presentation.Controllers;

public class AccountController : Controller
{
    private readonly IAuthenticationService _authService;
    private readonly IUserService _userService;
    private readonly ISubjectService _subjectService;
    private readonly IConfiguration _configuration;
    private readonly IJwtService _jwtService;

    public AccountController(
        IAuthenticationService authService,
        IUserService userService,
        ISubjectService subjectService,
        IConfiguration configuration,
        IJwtService jwtService
    )
    {
        this._authService = authService;
        this._userService = userService;
        this._subjectService = subjectService;
        this._configuration = configuration;
        this._jwtService = jwtService;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var result = await _authService.AuthenticateUserAsync(model.Email, model.Password);
        if (!result.Success)
        {
            // Show login failure message
            ModelState.AddModelError(result.Key, result.Message!);

            return View(model);
        }
        else
        {
            // Log in the user and redirect
            // Generate JWT token
            var token = await _jwtService.GenerateJwtTokenAsync(result.User!); // I know .User isnt null because it is always assigned when the operation is a success

            // Set the token in a cookie or send it in the response
            Response.Cookies.Append(
                "AuthToken",
                token,
                new CookieOptions
                {
                    HttpOnly = true, // Prevent client-side access
                    Secure = false, // Set to true in production
                    SameSite = SameSiteMode.Strict,
                }
            );

            return RedirectToAction("Index", "Home");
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
        AuthResult result = await _userService.CreateUserAsync(
            model.Name,
            model.LastName,
            model.Email,
            model.Password
        );
        if (result.Success)
        {
            // Create session
            HttpContext.Session.SetString("User", model.Email);
            return RedirectToAction("Index", "Home");
        }
        else
        {
            ModelState.AddModelError(result.Key, result.Message!);
            return View(model);
        }
    }

    public async Task<IActionResult> Profile()
    {
        string? token = Request.Cookies["AuthToken"];
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToAction("Login", "Account");
        }

        UserDTO user = await _jwtService.ValidateJwtTokenAsync(token);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }
        if (user.IsAdmin)
        {
            return RedirectToAction("AdminProfile", "Account");
        }

        return RedirectToAction("UserProfile");
    }

    public async Task<IActionResult> UserProfile()
    {
        string? token = Request.Cookies["AuthToken"];
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToAction("Login", "Account");
        }
        UserDTO user = await _jwtService.ValidateJwtTokenAsync(token);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        SubjectServiceResponse response = await _subjectService.GetAllSubjectsFromUserAsync(
            user.UserID
        );
        List<SubjectDTO> subjects = response.SubjectList;

        ProfileViewModel model = new ProfileViewModel { User = user, Subjects = subjects };

        return View("UserProfile", model);
    }

    public IActionResult AdminProfile()
    {
        return View();
    }

    public IActionResult Logout()
    {
        // Clear the cookie when the user logs out
        Response.Cookies.Delete("AuthToken");
        return RedirectToAction("Login");
    }
}
