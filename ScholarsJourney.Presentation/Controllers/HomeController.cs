using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ScholarsJourney.Presentation.Models;

namespace ScholarsJourney.Presentation.Controllers;

public class HomeController : Controller
{
    private readonly IUserService _userService;
    private readonly ISubjectService _subjectService;
    private readonly IAuthenticationService _authService;

    public HomeController(
        IUserService userService,
        ISubjectService subjectService,
        IAuthenticationService authService
    )
    {
        this._userService = userService;
        this._subjectService = subjectService;
        this._authService = authService;
    }

    public async Task<IActionResult> Index(int? subjectID)
    {
        string? token = Request.Cookies["AuthToken"];
        if (string.IsNullOrEmpty(token))
        {
            return RedirectToAction("Login", "Account");
        }

        UserDTO user = await _authService.ValidateJwtTokenAsync(token);
        if (user == null)
        {
            return RedirectToAction("Login", "Account");
        }

        // Retrieve User data
        var userServiceResponse = await _userService.GetUserSubjectsAsync(user.UserID);
        if (!userServiceResponse.Success)
        {
            return RedirectToAction("Error");
        }

        List<SubjectDTO> subjects = userServiceResponse.SubjectList;
        SubjectDTO? selectedSubject = null;

        if (subjectID.HasValue)
        {
            selectedSubject = subjects.FirstOrDefault(s => s.SubjectID == subjectID.Value);
        }
        else
        {
            selectedSubject = subjects.FirstOrDefault();
        }

        if (selectedSubject == null)
        {
            return View(new SubjectViewModel { Subjects = subjects });
        }

        int selectedSubjectID = selectedSubject.SubjectID;
        SubjectServiceResponse subjectServiceResponse =
            await _subjectService.GetSubjectSessionsAsync(selectedSubjectID);
        if (!subjectServiceResponse.Success)
        {
            RedirectToAction("Error");
        }

        List<SessionDTO> selectedSubjectSessions = subjectServiceResponse.SessionList;
        // I wil use var to allow in the future more view models to be implemented
        var viewModel = new SubjectViewModel()
        {
            Subjects = userServiceResponse.SubjectList,
            SelectedSubjectSessions = selectedSubjectSessions,
            SelectedSubjectID = selectedSubjectID,
        };

        return View(viewModel);
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
        );
    }
}
