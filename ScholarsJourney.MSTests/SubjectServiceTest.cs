using Moq;
using ScholarsJourney.Business;

namespace ScholarsJourney.MSTests;

[TestClass]
public class SubjectServiceTest
{
    private Mock<ISubjectRepository> _mockSubjectRepository = null!;
    private Mock<ISubjectUserService> _mockUserService = null!;
    private Mock<ISubjectMilestoneService> _mockMilestoneService = null!;
    private Mock<IAccoladeService> _mockAccoladeService = null!;
    private SubjectService _subjectService = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockSubjectRepository = new Mock<ISubjectRepository>();
        _mockUserService = new Mock<ISubjectUserService>();
        _mockMilestoneService = new Mock<ISubjectMilestoneService>();
        _mockAccoladeService = new Mock<IAccoladeService>();

        _subjectService = new SubjectService(
            _mockSubjectRepository.Object,
            _mockUserService.Object,
            _mockMilestoneService.Object,
            _mockAccoladeService.Object
        );
    }

    [TestMethod]
    public async Task CreateSubjectAsync_WithValidInput_ReturnsSuccess()
    {
        // Arrange
        int userId = 1;
        int milestoneId = 2;
        string title = "Math";
        int subjectId = 123;

        var user = new User
        {
            UserID = userId,
            Name = "John",
            LastName = "Doe",
            Email = "john@example.com",
            RegistrationDate = DateTime.UtcNow,
            PasswordHash = "",
        };

        var milestone = new Milestone
        {
            MilestoneID = milestoneId,
            Name = "Beginner",
            Time = 10,
            ImagePath = String.Empty,
            AccoladeImagePath = String.Empty,
        };

        _mockUserService.Setup(s => s.GetUserObjectAsync(userId)).ReturnsAsync(user);
        _mockMilestoneService
            .Setup(s => s.GetMilestoneObjectAsync(milestoneId))
            .ReturnsAsync(milestone);
        _mockSubjectRepository
            .Setup(r => r.CreateSubjectAsync(It.IsAny<Subject>()))
            .ReturnsAsync(subjectId);

        // Act
        var result = await _subjectService.CreateSubjectAsync(title, userId, milestoneId);

        // Assert
        Assert.IsTrue(result.Success);
        Assert.AreEqual(subjectId, result.SubjectID);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public async Task CreateSubjectAsync_WithMissingUser_Throws()
    {
        _mockUserService
            .Setup(s => s.GetUserObjectAsync(It.IsAny<int>()))
            .ReturnsAsync((User?)null);
        await _subjectService.CreateSubjectAsync("Test", 1, 1);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public async Task CreateSubjectAsync_WithMissingMilestone_Throws()
    {
        var user = new User
        {
            UserID = 1,
            Name = "Alice",
            LastName = "Smith",
            Email = "alice@example.com",
            RegistrationDate = DateTime.UtcNow,
            PasswordHash = "",
        };

        _mockUserService.Setup(s => s.GetUserObjectAsync(It.IsAny<int>())).ReturnsAsync(user);
        _mockMilestoneService
            .Setup(s => s.GetMilestoneObjectAsync(It.IsAny<int>()))
            .ReturnsAsync((Milestone?)null);

        await _subjectService.CreateSubjectAsync("Test", 1, 1);
    }

    [TestMethod]
    public async Task CalculateProgressPercentageAsync_WithSessions_ReturnsCorrectPercentage()
    {
        var subjectId = 1;

        var user = new User
        {
            UserID = 1,
            Name = "Jane",
            LastName = "Doe",
            Email = "jane@example.com",
            RegistrationDate = DateTime.UtcNow,
            PasswordHash = "",
        };

        var milestone = new Milestone
        {
            MilestoneID = 1,
            Name = "Milestone A",
            Time = 2,
            ImagePath = String.Empty,
            AccoladeImagePath = String.Empty,
        };

        var subject = new Subject
        {
            SubjectID = subjectId,
            Title = "Science",
            CreationDate = DateTime.UtcNow,
            UserID = user.UserID,
            MilestoneID = milestone.MilestoneID,
            User = user,
            Milestone = milestone,
        };

        var sessions = new List<Session>
        {
            new Session
            {
                SessionID = 1,
                SessionNumber = 1,
                TimeInSeconds = 1800,
                NumberOfBreaks = 2,
                Date = DateTime.UtcNow,
                CreationDate = DateTime.UtcNow,
                Description = "Session 1",
                SubjectID = subjectId,
                Subject = subject,
            },
            new Session
            {
                SessionID = 2,
                SessionNumber = 2,
                TimeInSeconds = 1800,
                NumberOfBreaks = 1,
                Date = DateTime.UtcNow,
                CreationDate = DateTime.UtcNow,
                Description = "Session 2",
                SubjectID = subjectId,
                Subject = subject,
            },
        };

        _mockSubjectRepository.Setup(r => r.GetSubjectAsync(subjectId)).ReturnsAsync(subject);
        _mockSubjectRepository
            .Setup(r => r.GetSubjectSessionsAsync(subjectId))
            .ReturnsAsync(sessions);

        var result = await _subjectService.CalculateProgressPercentageAsync(subjectId);

        Assert.AreEqual(50.0, result);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public async Task CalculateProgressPercentageAsync_WithMissingSubject_Throws()
    {
        _mockSubjectRepository
            .Setup(r => r.GetSubjectAsync(It.IsAny<int>()))
            .ReturnsAsync((Subject?)null);
        await _subjectService.CalculateProgressPercentageAsync(99);
    }

    [TestMethod]
    [ExpectedException(typeof(InvalidOperationException))]
    public async Task CalculateProgressPercentageAsync_WithMissingMilestone_Throws()
    {
        var user = new User
        {
            UserID = 1,
            Name = "Test",
            LastName = "User",
            Email = "test@example.com",
            RegistrationDate = DateTime.UtcNow,
            PasswordHash = "",
        };

        var subject = new Subject
        {
            SubjectID = 1,
            Title = "Chemistry",
            CreationDate = DateTime.UtcNow,
            UserID = user.UserID,
            MilestoneID = 0,
            User = user,
            Milestone = null!,
        };

        _mockSubjectRepository.Setup(r => r.GetSubjectAsync(1)).ReturnsAsync(subject);

        await _subjectService.CalculateProgressPercentageAsync(1);
    }
}
