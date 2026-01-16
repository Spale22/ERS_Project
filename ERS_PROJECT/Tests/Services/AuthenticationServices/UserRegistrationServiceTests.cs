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
    public class UserRegistrationServiceTests
    {
        private Mock<IUserRepository> _userRepository;
        private Mock<ILoggerService> _loggerService;
        private UserRegistrationService _userRegistrationService;

        [SetUp]
        public void Setup()
        {
            _userRepository = new Mock<IUserRepository>();
            _loggerService = new Mock<ILoggerService>();
            _userRegistrationService = new UserRegistrationService(_userRepository.Object, _loggerService.Object);
        }

        [Test]
        [TestCase("new_user", "password123", "John", "Doe", UsersRole.Administrator)]
        [TestCase("engineer_new", "securePass", "Jane", "Smith", UsersRole.ChiefEngineer)]
        [TestCase("tech_user", "myPassword", "Mike", "Johnson", UsersRole.OperationalTechnician)]
        public void Registration_NewUser_ReturnsSuccessAndUser(string username, string password, string name, string lastName, UsersRole role)
        {
            var newUser = new User(username, password, name, lastName, role);
            var emptyUser = new User(); 

            _userRepository
                .Setup(x => x.GetUserByUserName(username))
                .Returns(emptyUser);
            _userRepository
                .Setup(x => x.AddUser(newUser))
                .Returns(true);

            var (success, returnedUser) = _userRegistrationService.Registration(newUser);

            Assert.That(success, Is.True);
            Assert.That(returnedUser, Is.Not.Null);
            Assert.That(returnedUser.UserName, Is.EqualTo(username));
            Assert.That(returnedUser.Name, Is.EqualTo(name));
            Assert.That(returnedUser.LastName, Is.EqualTo(lastName));
            Assert.That(returnedUser.Role, Is.EqualTo(role));
            Assert.That(returnedUser.Id, Is.EqualTo(newUser.Id));

            _userRepository.Verify(
                x => x.AddUser(newUser),
                Times.Once
            );

            _loggerService.Verify(
                x => x.Log(LogType.INFO, "User registered successfully"),
                Times.Once
            );
        }

        [Test]
        public void Registration_ExistingUser_ReturnsFailureAndEmptyUser()
        {
            string username = "existing_user";
            var existingUser = new User(username, "oldPassword", "Existing", "User", UsersRole.Administrator);
            var newUser = new User(username, "newPassword", "New", "User", UsersRole.ChiefEngineer);

            _userRepository
                .Setup(x => x.GetUserByUserName(username))
                .Returns(existingUser); 

            var (success, returnedUser) = _userRegistrationService.Registration(newUser);

            Assert.That(success, Is.False);
            Assert.That(returnedUser, Is.Not.Null);
            Assert.That(returnedUser.Id, Is.EqualTo(Guid.Empty));
            Assert.That(returnedUser.UserName, Is.EqualTo(string.Empty));

            _userRepository.Verify(
                x => x.AddUser(It.IsAny<User>()),
                Times.Never
            );

            _loggerService.Verify(
                x => x.Log(LogType.WARNING, "User with selected username already exists"),
                Times.Once
            );
        }

        [Test]
        public void Registration_RepositoryAddFails_ReturnsFailureAndEmptyUser()
        {
            var newUser = new User("test_user", "password", "Test", "User", UsersRole.OperationalTechnician);
            var emptyUser = new User();

            _userRepository
                .Setup(x => x.GetUserByUserName(newUser.UserName))
                .Returns(emptyUser); 
            _userRepository
                .Setup(x => x.AddUser(newUser))
                .Returns(false);

            var (success, returnedUser) = _userRegistrationService.Registration(newUser);

            Assert.That(success, Is.False);
            Assert.That(returnedUser, Is.Not.Null);
            Assert.That(returnedUser.Id, Is.EqualTo(Guid.Empty));

            _userRepository.Verify(
                x => x.AddUser(newUser),
                Times.Once
            );

            _loggerService.Verify(
                x => x.Log(LogType.ERROR, "User registration unsuccessful"),
                Times.Once
            );
        }

        [Test]
        public void Registration_EmptyUsernameInExistingUser_AllowsRegistration()
        {
            var newUser = new User("valid_user", "password", "Valid", "User", UsersRole.Administrator);
            var emptyUser = new User(); 

            _userRepository
                .Setup(x => x.GetUserByUserName(newUser.UserName))
                .Returns(emptyUser);
            _userRepository
                .Setup(x => x.AddUser(newUser))
                .Returns(true);

            var (success, returnedUser) = _userRegistrationService.Registration(newUser);

            Assert.That(success, Is.True);
            Assert.That(returnedUser.UserName, Is.EqualTo(newUser.UserName));

            _loggerService.Verify(
                x => x.Log(LogType.INFO, "User registered successfully"),
                Times.Once
            );
        }

        [Test]
        public void Registration_NullUser_HandlesGracefully()
        {
            User nullUser = null;

            Assert.Throws<NullReferenceException>(() => _userRegistrationService.Registration(nullUser));
        }

        [Test]
        public void Registration_UserWithEmptyUsername_StillChecksForExistence()
        {
            var newUser = new User("", "password", "Test", "User", UsersRole.Administrator);
            var emptyUser = new User();

            _userRepository
                .Setup(x => x.GetUserByUserName(""))
                .Returns(emptyUser);
            _userRepository
                .Setup(x => x.AddUser(newUser))
                .Returns(true);

            var (success, returnedUser) = _userRegistrationService.Registration(newUser);

            Assert.That(success, Is.True);

            _userRepository.Verify(
                x => x.GetUserByUserName(""),
                Times.Once
            );
        }

        [Test]
        public void Registration_CaseSensitiveUsername_TreatsAsDifferent()
        {
            var existingUser = new User("TestUser", "password", "Existing", "User", UsersRole.Administrator);
            var newUser = new User("testuser", "password", "New", "User", UsersRole.ChiefEngineer); 
            var emptyUser = new User();

            _userRepository
                .Setup(x => x.GetUserByUserName("TestUser"))
                .Returns(existingUser);
            _userRepository
                .Setup(x => x.GetUserByUserName("testuser"))
                .Returns(emptyUser); 
            _userRepository
                .Setup(x => x.AddUser(newUser))
                .Returns(true);

            var (success, returnedUser) = _userRegistrationService.Registration(newUser);

            Assert.That(success, Is.True);
            Assert.That(returnedUser.UserName, Is.EqualTo("testuser"));

            _loggerService.Verify(
                x => x.Log(LogType.INFO, "User registered successfully"),
                Times.Once
            );
        }

        [TearDown]
        public void TearDown()
        {
            _userRepository = null;
            _loggerService = null;
            _userRegistrationService = null;
        }
    }
}