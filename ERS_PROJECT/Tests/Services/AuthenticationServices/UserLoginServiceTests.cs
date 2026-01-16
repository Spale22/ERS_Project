using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;
using Moq;
using NUnit.Framework;
using Services.AuthenticationServices;

namespace Tests.Services.AuthenticationServices
{
    [TestFixture]
    public class UserLoginServiceTests
    {
        private Mock<IUserRepository> _userRepository;
        private Mock<ILoggerService> _loggerService;
        private UserLoginService _userLoginService;

        [SetUp]
        public void Setup()
        {
            _userRepository = new Mock<IUserRepository>();
            _loggerService = new Mock<ILoggerService>();
            _userLoginService = new UserLoginService(_userRepository.Object, _loggerService.Object);
        }

        [Test]
        [TestCase("admin", "password123")]
        [TestCase("john_doe", "mySecretPass")]
        [TestCase("engineer", "techPass456")]
        public void Login_ValidCredentials_ReturnsSuccessAndUser(string username, string password)
        {
            var expectedUser = new User(username, password, "Test", "User", UsersRole.Administrator);

            _userRepository
                .Setup(x => x.GetUserByUserName(username))
                .Returns(expectedUser);

            var (success, user) = _userLoginService.Login(username, password);

            Assert.That(success, Is.True);
            Assert.That(user, Is.Not.Null);
            Assert.That(user.UserName, Is.EqualTo(username));
            Assert.That(user.Password, Is.EqualTo(password));
            Assert.That(user.Id, Is.EqualTo(expectedUser.Id));

            _loggerService.Verify(
                x => x.Log(LogType.INFO, "User logged in successfully"),
                Times.Once
            );
        }

        [Test]
        public void Login_UserNotFound_ReturnsFailureAndEmptyUser()
        {
            string username = "nonexistent";
            string password = "password";
            var emptyUser = new User(); 

            _userRepository
                .Setup(x => x.GetUserByUserName(username))
                .Returns(emptyUser);

            var (success, user) = _userLoginService.Login(username, password);

            Assert.That(success, Is.False);
            Assert.That(user, Is.Not.Null);
            Assert.That(user.Id, Is.EqualTo(Guid.Empty));
            Assert.That(user.UserName, Is.EqualTo(string.Empty));

            _loggerService.Verify(
                x => x.Log(LogType.ERROR, "User login unsuccessful"),
                Times.Once
            );
        }

        [Test]
        public void Login_WrongPassword_ReturnsFailureAndEmptyUser()
        {
            string username = "testuser";
            string correctPassword = "correctPassword";
            string wrongPassword = "wrongPassword";
            var existingUser = new User(username, correctPassword, "Test", "User", UsersRole.ChiefEngineer);

            _userRepository
                .Setup(x => x.GetUserByUserName(username))
                .Returns(existingUser);

            var (success, user) = _userLoginService.Login(username, wrongPassword);

            Assert.That(success, Is.False);
            Assert.That(user, Is.Not.Null);
            Assert.That(user.Id, Is.EqualTo(Guid.Empty));
            Assert.That(user.UserName, Is.EqualTo(string.Empty));

            _loggerService.Verify(
                x => x.Log(LogType.ERROR, "User login unsuccessful"),
                Times.Once
            );
        }

        [Test]
        [TestCase("", "password")]
        [TestCase("username", "")]
        [TestCase("", "")]
        public void Login_EmptyCredentials_ReturnsFailure(string username, string password)
        {
            var emptyUser = new User();

            _userRepository
                .Setup(x => x.GetUserByUserName(username))
                .Returns(emptyUser);

            var (success, user) = _userLoginService.Login(username, password);

            Assert.That(success, Is.False);
            Assert.That(user.UserName, Is.EqualTo(string.Empty));

            _loggerService.Verify(
                x => x.Log(LogType.ERROR, "User login unsuccessful"),
                Times.Once
            );
        }

        [Test]
        public void Login_NullCredentials_ReturnsFailure()
        {
            var emptyUser = new User();

            _userRepository
                .Setup(x => x.GetUserByUserName(It.IsAny<string>()))
                .Returns(emptyUser);

            var (success, user) = _userLoginService.Login(null, null);

            Assert.That(success, Is.False);

            _loggerService.Verify(
                x => x.Log(LogType.ERROR, "User login unsuccessful"),
                Times.Once
            );
        }

        [Test]
        public void Login_CaseSensitiveUsername_ReturnsFailure()
        {
            string correctUsername = "TestUser";
            string incorrectUsername = "testuser"; 
            string password = "password";
            var existingUser = new User(correctUsername, password, "Test", "User", UsersRole.Administrator);
            var emptyUser = new User();

            _userRepository
                .Setup(x => x.GetUserByUserName(correctUsername))
                .Returns(existingUser);
            _userRepository
                .Setup(x => x.GetUserByUserName(incorrectUsername))
                .Returns(emptyUser);

            var (success, user) = _userLoginService.Login(incorrectUsername, password);

            Assert.That(success, Is.False);

            _loggerService.Verify(
                x => x.Log(LogType.ERROR, "User login unsuccessful"),
                Times.Once
            );
        }

        [Test]
        public void Login_UserFoundButPasswordMismatch_ReturnsFailureWithEmptyUser()
        {
            string username = "validuser";
            string storedPassword = "correctpassword";
            string attemptedPassword = "wrongpassword";
            var existingUser = new User(username, storedPassword, "Valid", "User", UsersRole.OperationalTechnician);

            _userRepository
                .Setup(x => x.GetUserByUserName(username))
                .Returns(existingUser);

            var (success, returnedUser) = _userLoginService.Login(username, attemptedPassword);

            Assert.That(success, Is.False);
            Assert.That(returnedUser.UserName, Is.EqualTo(string.Empty));
            Assert.That(returnedUser.Id, Is.EqualTo(Guid.Empty));

            _userRepository.Verify(
                x => x.GetUserByUserName(username),
                Times.Once
            );
        }

        [TearDown]
        public void TearDown()
        {
            _userRepository = null;
            _loggerService = null;
            _userLoginService = null;
        }
    }
}