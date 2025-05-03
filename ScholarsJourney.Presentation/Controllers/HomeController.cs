using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ScholarsJourney.Presentation.Models;

namespace ScholarsJourney.Presentation.Controllers;

public class HomeController : Controller
{
    private readonly IUserService _userService;
    private readonly ISubjectService _subjectService;
    private readonly IAuthenticationService _authService;
    private readonly ISessionService _sessionService;
    private readonly IMilestoneService _milestoneService;

    public HomeController(
        IMilestoneService milestoneService,
        IUserService userService,
        ISubjectService subjectService,
        IAuthenticationService authService,
        ISessionService sessionService
    )
    {
        this._milestoneService = milestoneService;
        this._userService = userService;
        this._subjectService = subjectService;
        this._authService = authService;
        this._sessionService = sessionService;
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

        MilestoneServiceResponse response = await _milestoneService.GetMilestoneImagePathAsync(selectedSubject.MilestoneID);
        if (!response.Success)
        {
            return RedirectToAction("Error");
        }

        int milestoneTime = await _milestoneService.GetMilestoneTimeAsync(selectedSubject.MilestoneID);

        // I wil use var to allow in the future more view models to be implemented
        var viewModel = new SubjectViewModel()
        {
            Subjects = userServiceResponse.SubjectList,
            SelectedSubjectSessions = selectedSubjectSessions,
            SelectedSubjectID = selectedSubjectID,
            ProgressPercentage = selectedSubject.ProgressPercentage,
            ImagePath = response.ImagePath ?? string.Empty,
            MilestoneTime = milestoneTime,
        };

        return View(viewModel);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EndSession(SessionInputModel input){
        if (!ModelState.IsValid){
            return RedirectToAction("Error");
        }

        string? token = Request.Cookies["AuthToken"];
        if (string.IsNullOrEmpty(token))
            return RedirectToAction("Login", "Account");

        UserDTO user = await _authService.ValidateJwtTokenAsync(token);
        if (user == null)
            return RedirectToAction("Login", "Account");

        var dto = new SessionDTO
        {
            // SessionNumber assignment is handled in the Business Layer
            SessionNumber = 0,
            TimeInSeconds = (int)(input.TimeInSeconds / 3600),
            NumberOfBreaks = input.NumberOfBreaks,
            Date = DateTime.Now,
            Description = input.Description,
            SubjectID = input.SubjectID
        };

        var result = await _sessionService.CreateSessionAsync(dto);
        if (!result.Success)
            return RedirectToAction("Error");

        return RedirectToAction("Index", new { subjectID = input.SubjectID }); 
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(
            new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier }
        );
    }
}


// TODO: Calculate the progress percentage accurately (Check DB value)
// TODO: Try and update every 5 minutes the progress bar on the dashboard using JS and the same formula I'm using in the SubjectService