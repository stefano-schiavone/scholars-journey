using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ScholarsJourney.Presentation.Controllers;

public class AdminController : Controller
{
    private readonly ISubjectService _subjectService;
    private readonly IUserService _userService;
    private readonly ISessionService _sessionService;

    public AdminController(
        ISubjectService subjectService,
        IUserService userService,
        ISessionService sessionService
    )
    {
        this._subjectService = subjectService;
        this._userService = userService;
        this._sessionService = sessionService;
    }

    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Dashboard()
    {
        MilestoneUsageDTO mostUsedMilestones = await _subjectService.GetMostUsedMilestonesAsync();

        var model = new DashboardViewModel
        {
            MilestoneLabels = mostUsedMilestones.MilestoneNames,
            MilestoneCounts = mostUsedMilestones.MilestoneData,
            NewUsers = await _userService.GetAmountOfNewUsersAsync(),
            NewSubjects = await _subjectService.GetAmountOfNewSubjectsAsync(),
            NewSessions = await _sessionService.GetAmountOfNewSessionsAsync(),
        };

        return View(model);
    }
}
