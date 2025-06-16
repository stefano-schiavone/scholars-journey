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

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Dashboard()
    {
        MilestoneUsageDTO mostUsedMilestones = await _subjectService.GetMostUsedMilestonesAsync();

        var model = new AdminDashboardViewModel
        {
            MilestoneLabels = mostUsedMilestones.MilestoneNames,
            MilestoneCounts = mostUsedMilestones.MilestoneData,
            NewUsers = await _userService.GetAmountOfNewUsersAsync(),
            NewSubjects = await _subjectService.GetAmountOfNewSubjectsAsync(),
            NewSessions = await _sessionService.GetAmountOfNewSessionsAsync(),
        };

        return View(model);
    }

    [HttpGet]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Users()
    {
        List<UserDTO> users = await _userService.GetAllUsersAsync();

        var model = new AdminUserViewModel { Users = users };

        return View(model);
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> UpdateOrDeleteUser(AdminUserInputModel model)
    {
        if (!ModelState.IsValid)
        {
            foreach (var entry in ModelState)
            {
                string field = entry.Key;
                foreach (var error in entry.Value.Errors)
                {
                    Console.WriteLine(
                        $"ModelState Error - Field: {field}, Message: {error.ErrorMessage}, Exception: {error.Exception?.Message}"
                    );
                }
            }
            return RedirectToAction("Users");
        }

        if (model.ActionType == "Update")
        {
            UserDTO user = new UserDTO
            {
                UserID = model.UserID,
                Name = model.Name,
                LastName = model.LastName,
                Email = model.Email,
                IsAdmin = model.IsAdmin,
            };

            await _userService.UpdateUserAsync(user);
        }
        else if (model.ActionType == "Delete")
        {
            await _userService.DeleteUserAsync(model.UserID);
        }

        return RedirectToAction("Users");
    }
}
