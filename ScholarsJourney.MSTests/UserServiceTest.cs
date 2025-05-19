using Microsoft.Extensions.Logging;
using Moq;
using ScholarsJourney.Business;

namespace ScholarsJourney.MSTests;

[TestClass]
public class UserServiceTest
{
    private Mock<IUserRepository> _mockUserRepository = null!;
    private Mock<ILogger<UserService>> _mockLogger = null!;
    private Mock<IPasswordHasherService> _mockPasswordHasherService = null!;
    private UserService _userService = null!;

    [TestInitialize]
    public void Setup()
    {
        _mockUserRepository = new Mock<IUserRepository>();
        _mockLogger = new Mock<ILogger<UserService>>();
        _mockPasswordHasherService = new Mock<IPasswordHasherService>();

        _userService = new UserService(
            _mockUserRepository.Object,
            _mockLogger.Object,
            _mockPasswordHasherService.Object
        );
    }

    [TestMethod]
    public async Task CreateUserAsync_WithValidInput_ReturnsSuccess()
    {
        string email = "test@example.com";
        string password = "securePassword";

        _mockUserRepository.Setup(r => r.GetUserAsync(email)).ReturnsAsync((User?)null);
        _mockPasswordHasherService
            .Setup(h => h.HashPassword(null!, password))
            .Returns("hashedPassword");

        var result = await _userService.CreateUserAsync("John", "Doe", email, password);

        Assert.IsTrue(result.Success);
        Assert.AreEqual(result.Key, "");
        Assert.IsNotNull(result.User);
        Assert.AreEqual(email, result.User?.Email);
    }

    [TestMethod]
    public async Task CreateUserAsync_WithExistingEmail_ReturnsError()
    {
        var existingUser = new User
        {
            UserID = 1,
            Name = "Existing",
            LastName = "User",
            Email = "existing@example.com",
            RegistrationDate = DateTime.UtcNow,
            PasswordHash = "",
        };

        _mockUserRepository
            .Setup(r => r.GetUserAsync(existingUser.Email))
            .ReturnsAsync(existingUser);

        var result = await _userService.CreateUserAsync(
            existingUser.Name,
            existingUser.LastName,
            existingUser.Email,
            "password123"
        );

        Assert.IsFalse(result.Success);
        Assert.AreEqual("Email", result.Key);
    }

    [TestMethod]
    public async Task CreateUserAsync_WithInvalidName_ReturnsError()
    {
        var result = await _userService.CreateUserAsync("A", "Doe", "test@test.com", "password123");
        Assert.IsFalse(result.Success);
        Assert.AreEqual("Name", result.Key);
    }

    [TestMethod]
    public async Task CreateUserAsync_WithInvalidLastName_ReturnsError()
    {
        var result = await _userService.CreateUserAsync(
            "John",
            "D",
            "test@test.com",
            "password123"
        );
        Assert.IsFalse(result.Success);
        Assert.AreEqual("LastName", result.Key);
    }

    [TestMethod]
    public async Task CreateUserAsync_WithInvalidEmail_ReturnsError()
    {
        var result = await _userService.CreateUserAsync(
            "John",
            "Doe",
            "invalidEmail",
            "password123"
        );
        Assert.IsFalse(result.Success);
        Assert.AreEqual("Email", result.Key);
    }

    [TestMethod]
    public async Task CreateUserAsync_WithInvalidPassword_ReturnsError()
    {
        var result = await _userService.CreateUserAsync("John", "Doe", "test@test.com", "123");
        Assert.IsFalse(result.Success);
        Assert.AreEqual("Password", result.Key);
    }

    [TestMethod]
    public async Task GetUserObjectAsync_WithValidId_ReturnsUser()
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

        _mockUserRepository.Setup(r => r.GetUserAsync(1)).ReturnsAsync(user);

        var result = await _userService.GetUserObjectAsync(1);

        Assert.IsNotNull(result);
        Assert.AreEqual(user.Email, result?.Email);
    }

    [TestMethod]
    public async Task GetUserObjectAsync_WithInvalidId_ReturnsNull()
    {
        _mockUserRepository.Setup(r => r.GetUserAsync(99)).ReturnsAsync((User?)null);
        var result = await _userService.GetUserObjectAsync(99);
        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task GetUserAsync_WithValidEmail_ReturnsUserDTO()
    {
        var user = new User
        {
            UserID = 1,
            Name = "Bob",
            LastName = "Johnson",
            Email = "bob@example.com",
            RegistrationDate = DateTime.UtcNow,
            PasswordHash = "",
        };

        _mockUserRepository.Setup(r => r.GetUserAsync(user.Email)).ReturnsAsync(user);

        var result = await _userService.GetUserAsync(user.Email);

        Assert.IsNotNull(result);
        Assert.AreEqual(user.Email, result?.Email);
    }

    [TestMethod]
    public async Task GetUserAsync_WithInvalidEmail_ReturnsNull()
    {
        _mockUserRepository
            .Setup(r => r.GetUserAsync("unknown@example.com"))
            .ReturnsAsync((User?)null);
        var result = await _userService.GetUserAsync("unknown@example.com");
        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task GetAmountOfNewUsersAsync_ReturnsCorrectCounts()
    {
        var now = DateTime.UtcNow;

        var users = new List<User>
        {
            new User
            {
                UserID = 1,
                Name = "A",
                LastName = "B",
                Email = "a@b.com",
                RegistrationDate = now.AddHours(-10),
                PasswordHash = "",
            },
            new User
            {
                UserID = 2,
                Name = "B",
                LastName = "C",
                Email = "b@c.com",
                RegistrationDate = now.AddHours(-30),
                PasswordHash = "",
            },
            new User
            {
                UserID = 3,
                Name = "C",
                LastName = "D",
                Email = "c@d.com",
                RegistrationDate = now.AddHours(-60),
                PasswordHash = "",
            },
        };

        _mockUserRepository
            .Setup(r => r.GetUsersRegisteredAfterAsync(It.IsAny<DateTime>()))
            .ReturnsAsync(users);

        var result = await _userService.GetAmountOfNewUsersAsync();

        Assert.AreEqual(3, result.Count);
        Assert.AreEqual(1, result[0]); // last 24h
        Assert.AreEqual(1, result[1]); // 24-48h
        Assert.AreEqual(1, result[2]); // 48-72h
    }
}
