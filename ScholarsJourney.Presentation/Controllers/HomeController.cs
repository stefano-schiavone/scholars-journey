using System.Diagnostics;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ScholarsJourney.Presentation.Models;

namespace ScholarsJourney.Presentation.Controllers;

public class HomeController : Controller
{
    private readonly IUserService _userService;
    private readonly ISubjectService _subjectService;
    private readonly IJwtService _jwtService;
    private readonly IAuthenticationService _authService;
    private readonly ISessionService _sessionService;
    private readonly IMilestoneService _milestoneService;

    public HomeController(
        IMilestoneService milestoneService,
        IUserService userService,
        ISubjectService subjectService,
        IAuthenticationService authService,
        ISessionService sessionService,
        IJwtService jwtService
    )
    {
        this._milestoneService = milestoneService;
        this._userService = userService;
        this._subjectService = subjectService;
        this._authService = authService;
        this._sessionService = sessionService;
        this._jwtService = jwtService;
    }

    [Authorize]
    public async Task<IActionResult> Index(int? subjectID)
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
            return RedirectToAction("Dashboard", "Admin");
        }

        // Retrieve User data
        var userServiceResponse = await _subjectService.GetAllSubjectsFromUserAsync(user.UserID);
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

        List<MilestoneDTO> allMilestones = await _milestoneService.GetAllMilestonesAsync();

        if (selectedSubject == null)
        {
            return View(
                new SubjectViewModel { Subjects = subjects, AllMilestones = allMilestones }
            );
        }

        int selectedSubjectID = selectedSubject.SubjectID;
        SubjectServiceResponse subjectServiceResponse =
            await _subjectService.GetSubjectSessionsAsync(selectedSubjectID);
        if (!subjectServiceResponse.Success)
        {
            return RedirectToAction("Error");
        }

        List<SessionDTO> selectedSubjectSessions = subjectServiceResponse.SessionList;

        MilestoneDTO? milestoneDTO = await _milestoneService.GetMilestoneAsync(
            selectedSubject.MilestoneID
        );

        if (milestoneDTO == null)
        {
            return RedirectToAction("Error");
        }

        // I wil use var to allow in the future more view models to be implemented
        var viewModel = new SubjectViewModel()
        {
            Subjects = userServiceResponse.SubjectList,
            SelectedSubjectSessions = selectedSubjectSessions,
            SelectedSubjectID = selectedSubjectID,
            ProgressPercentage = selectedSubject.ProgressPercentage,
            ImagePath = milestoneDTO!.ImagePath,
            MilestoneTime = milestoneDTO.Time,
            MilestoneName = milestoneDTO.Name,
            AllMilestones = allMilestones,
        };

        return View(viewModel);
    }

    [Authorize]
    [HttpPost]
    public async Task<IActionResult> CreateSubject(SubjectInputModel input)
    {
        if (!ModelState.IsValid)
        {
            return RedirectToAction("Error");
        }

        int userId = int.Parse(
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value
        );

        var user = await _userService.GetUserAsync(userId);
        if (user == null)
            return RedirectToAction("Login", "Account");

        SubjectDTO dto = new SubjectDTO
        {
            Title = input.SubjectTitle,
            ProgressPercentage = 0,
            MilestoneID = input.MilestoneID,
            UserID = user.UserID,
        };

        SubjectServiceResponse response = await _subjectService.CreateSubjectAsync(
            input.SubjectTitle,
            user.UserID,
            input.MilestoneID
        );

        return RedirectToAction("Index", new { subjectID = response.SubjectID });
    }

    [Authorize]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EndSession(SessionInputModel input)
    {
        if (!ModelState.IsValid)
        {
            return RedirectToAction("Error");
        }

        int userId = int.Parse(
            User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)!.Value
        );

        var user = await _userService.GetUserAsync(userId);
        if (user == null)
            return RedirectToAction("Login", "Account");

        SessionDTO dto = new SessionDTO
        {
            // SessionNumber assignment is handled in the Business Layer
            SessionNumber = 0,
            TimeInSeconds = input.TimeInSeconds,
            NumberOfBreaks = input.NumberOfBreaks,
            Date = DateTime.Now,
            Description = input.Description,
            SubjectID = input.SubjectID,
        };

        var result = await _sessionService.CreateSessionAsync(dto);
        if (!result.Success)
            return RedirectToAction("Error");

        if (input.IsCompleted)
        {
            bool success = await CompleteSubject(input.SubjectID);
            if (success)
                return RedirectToAction("Index", null);
            else
                return RedirectToAction("Error");
        }

        return RedirectToAction("Index", new { subjectID = input.SubjectID });
    }

    private async Task<bool> CompleteSubject(int subjectID)
    {
        var result = await _subjectService.CompleteSubjectAsync(subjectID);
        return result.Success;
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
        );
    }
}
