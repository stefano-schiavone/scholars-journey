using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScholarsJourney.Presentation.Models;

namespace ScholarsJourney.Presentation.Controllers;

public class AccountController : Controller
{
    private readonly IAuthenticationService _authService;
    private readonly IAuthenticationUserService _authenticationUserService;
    private readonly ISubjectService _subjectService;
    private readonly IUserService _userService;
    private readonly IAccoladeService _accoladeService;
    private readonly IConfiguration _configuration;
    private readonly IJwtService _jwtService;
    private readonly IWebHostEnvironment _environment;

    public AccountController(
        IAuthenticationService authService,
        IAuthenticationUserService authenticationUserService,
        ISubjectService subjectService,
        IUserService userService,
        IAccoladeService accoladeService,
        IConfiguration configuration,
        IJwtService jwtService,
        IWebHostEnvironment environment
    )
    {
        this._authService = authService;
        this._authenticationUserService = authenticationUserService;
        this._subjectService = subjectService;
        this._userService = userService;
        this._accoladeService = accoladeService;
        this._configuration = configuration;
        this._jwtService = jwtService;
        this._environment = environment;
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
            ModelState.AddModelError(result.Key, result.Message!);

            if (result.Key == "Email")
            {
                // Remove only the attempted value, not the errors
                if (ModelState.ContainsKey("Email"))
                {
                    var entry = ModelState["Email"];
                    entry!.RawValue = null;
                    entry.AttemptedValue = null;
                }

                model.Email = ""; // just in case
            }

            return View(model);
        }
        else
        {
            // Log in the user and redirect
            // Generate JWT token
            var token = _jwtService.GenerateJwtTokenAsync(result.User!); // I know .User isnt null because it is always assigned when the operation is a success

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
        AuthResult result = await _authenticationUserService.CreateUserAsync(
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

            if (result.Key == "Email")
            {
                // Remove only the attempted value, not the errors
                if (ModelState.ContainsKey("Email"))
                {
                    var entry = ModelState["Email"];
                    entry!.RawValue = null;
                    entry.AttemptedValue = null;
                }

                model.Email = ""; // just in case
            }

            return View(model);
        }
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> RefreshToken()
    {
        var userId = int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
        var user = await _userService.GetUserAsync(userId);

        if (user == null)
        {
            return Unauthorized();
        }

        var newToken = _jwtService.GenerateJwtTokenAsync(user);

        Response.Cookies.Append(
            "AuthToken",
            newToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = !_environment.IsDevelopment(),
                SameSite = SameSiteMode.Strict,
            }
        );

        return Ok(new { token = newToken });
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> Profile()
    {
        int userId = int.Parse(
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value
        );

        var user = await _userService.GetUserAsync(userId);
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

    // For displaying an error:
    // The model passed as parameter contains the ErrorMessage field already populated
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> ProfileWithError(ProfileViewModel model)
    {
        int userId = int.Parse(
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value
        );

        var user = await _userService.GetUserAsync(userId);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }
        if (user.IsAdmin)
        {
            return RedirectToAction("AdminProfileWithError", model);
        }

        return RedirectToAction("UserProfileWithError", model);
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> UserProfile()
    {
        int userId = int.Parse(
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value
        );

        var user = await _userService.GetUserAsync(userId);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        SubjectServiceResponse response = await _subjectService.GetAllSubjectsFromUserAsync(
            user.UserID
        );
        List<SubjectDTO> subjects = response.SubjectList;

        List<AccoladeDTO> accolades = await _accoladeService.GetAccoladesFromUserAsync(user.UserID);

        ProfileViewModel model = new ProfileViewModel
        {
            User = user,
            Subjects = subjects,
            Accolades = accolades,
        };

        return View("UserProfile", model);
    }

    // For displaying an error:
    // The model passed as parameter contains the ErrorMessage field already populated
    [HttpGet]
    [Authorize]
    public async Task<IActionResult> UserProfileWithError(ProfileViewModel model)
    {
        int userId = int.Parse(
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value
        );

        var user = await _userService.GetUserAsync(userId);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        SubjectServiceResponse response = await _subjectService.GetAllSubjectsFromUserAsync(
            user.UserID
        );
        List<SubjectDTO> subjects = response.SubjectList;

        // Keep the error Message but also include the user and subjects
        model.User = user;
        model.Subjects = subjects;

        return View("UserProfile", model);
    }

    [Authorize(Roles = "Admin")]
    public IActionResult AdminProfile()
    {
        return View();
    }

    // For displaying an error:
    // The model passed as parameter contains the ErrorMessage field already populated
    [HttpGet]
    [Authorize(Roles = "Admin")]
    public IActionResult AdminProfileWithError(ProfileViewModel model)
    {
        return View(model);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> ChangeEmail(string currentEmail, string newEmail)
    {
        if (string.IsNullOrEmpty(newEmail))
        {
            ProfileViewModel model = new ProfileViewModel { ErrorMessage = "Insert a valid email" };
            return RedirectToAction("ProfileWithError", model);
        }

        int userId = int.Parse(
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value
        );

        var user = await _userService.GetUserAsync(userId);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        // Check if new email is already taken
        var existingUser = await _authenticationUserService.GetUserObjectAsync(newEmail);
        if (existingUser != null)
        {
            ProfileViewModel model = new ProfileViewModel
            {
                ErrorMessage = "Email is already taken",
            };
            return RedirectToAction("ProfileWithError", model);
        }

        try
        {
            // Update the email
            await _authenticationUserService.UpdateUserEmailAsync(user.UserID, newEmail);
        }
        catch (InvalidDataException ex)
        {
            ProfileViewModel model = new ProfileViewModel { ErrorMessage = ex.Message };
            return RedirectToAction("ProfileWithError", model);
        }

        // Generate new token with updated email
        user.Email = newEmail;
        var newToken = _jwtService.GenerateJwtTokenAsync(user);

        // Update the cookie
        Response.Cookies.Append(
            "AuthToken",
            newToken,
            new CookieOptions
            {
                HttpOnly = true,
                Secure = false,
                SameSite = SameSiteMode.Strict,
            }
        );

        return RedirectToAction("Profile");
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> ChangePassword(
        string email,
        string currentPassword,
        string newPassword
    )
    {
        if (string.IsNullOrEmpty(currentPassword) || string.IsNullOrEmpty(newPassword))
        {
            ProfileViewModel model = new ProfileViewModel
            {
                ErrorMessage = "Both fields are required",
            };
            return RedirectToAction("ProfileWithError", model);
        }

        if (newPassword.Length < 3)
        {
            ProfileViewModel model = new ProfileViewModel
            {
                ErrorMessage = "New password must be at least 3 characters long",
            };
            return RedirectToAction("ProfileWithError", model);
        }

        int userId = int.Parse(
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value
        );

        var user = await _userService.GetUserAsync(userId);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        // Verify current password
        var authResult = await _authService.AuthenticateUserAsync(email, currentPassword);
        if (!authResult.Success)
        {
            ProfileViewModel model = new ProfileViewModel
            {
                ErrorMessage = "Current password is incorrect",
            };
            return RedirectToAction("ProfileWithError", model);
        }

        // Update password
        await _authenticationUserService.UpdateUserPasswordAsync(user.UserID, newPassword);

        return RedirectToAction("Profile");
    }

    public IActionResult Logout()
    {
        // Clear the cookie when the user logs out
        Response.Cookies.Delete("AuthToken");
        return RedirectToAction("Login");
    }
}
