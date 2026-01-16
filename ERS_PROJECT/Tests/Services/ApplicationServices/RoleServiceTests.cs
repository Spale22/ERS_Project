using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;
using Domain.Services;
using Moq;
using NUnit.Framework;
using Services.ApplicationServices;

namespace Tests.Services.ApplicationServices
{
    [TestFixture]
    public class RoleServiceTests
    {
        private Mock<IUserRepository> _userRepository;
        private Mock<ILoggerService> _loggerService;
        private RoleService _roleService;

        [SetUp]
        public void Setup()
        {
            _userRepository = new Mock<IUserRepository>();
            _loggerService = new Mock<ILoggerService>();
            _roleService = new RoleService(_userRepository.Object, _loggerService.Object);
        }

        [Test]
        [TestCase(UsersRole.ChiefEngineer)]
        [TestCase(UsersRole.OperationalTechnician)]
        [TestCase(UsersRole.Administrator)]
        public void AssignRole_AdminAssignsValidRole_ReturnsTrue(UsersRole newRole)
        {
            var admin = new User("admin", "password", "Admin", "User", UsersRole.Administrator);
            var targetUserId = Guid.NewGuid();
            var targetUser = new User("target", "password", "Target", "User", UsersRole.OperationalTechnician);

            _userRepository
                .Setup(x => x.GetUserById(targetUserId))
                .Returns(targetUser);

            var result = _roleService.AssignRole(admin, targetUserId, newRole);

            Assert.That(result, Is.True);
            Assert.That(targetUser.Role, Is.EqualTo(newRole));

            _loggerService.Verify(
                x => x.Log(LogType.INFO, "New role assigned successfully"),
                Times.Once
            );
        }

        [Test]
        public void AssignRole_NonAdminUser_ReturnsFalse()
        {
            var nonAdmin = new User("user", "password", "Regular", "User", UsersRole.ChiefEngineer);
            var targetUserId = Guid.NewGuid();
            var result = _roleService.AssignRole(nonAdmin, targetUserId, UsersRole.Administrator);

            Assert.That(result, Is.False);

            _loggerService.Verify(
                x => x.Log(LogType.WARNING, "Selected user role not defined"),
                Times.Once
            );

            _userRepository.Verify(
                x => x.GetUserById(It.IsAny<Guid>()),
                Times.Never
            );
        }

        [Test]
        public void AssignRole_UnknownRole_ReturnsFalse()
        {
            var admin = new User("admin", "password", "Admin", "User", UsersRole.Administrator);
            var targetUserId = Guid.NewGuid();
            var result = _roleService.AssignRole(admin, targetUserId, UsersRole.Unknown);

            Assert.That(result, Is.False);

            _loggerService.Verify(
                x => x.Log(LogType.WARNING, "Selected user role not defined"),
                Times.Once
            );
        }

        [Test]
        public void AssignRole_UserNotFound_ReturnsFalse()
        {
            var admin = new User("admin", "password", "Admin", "User", UsersRole.Administrator);
            var targetUserId = Guid.NewGuid();

            _userRepository
                .Setup(x => x.GetUserById(targetUserId))
                .Returns((User)null);

            var result = _roleService.AssignRole(admin, targetUserId, UsersRole.ChiefEngineer);

            Assert.That(result, Is.False);

            _loggerService.Verify(
                x => x.Log(LogType.ERROR, "User with selected ID doesn't exist"),
                Times.Once
            );
        }

        [Test]
        public void AssignRole_UserWithEmptyId_ReturnsFalse()
        {
            var admin = new User("admin", "password", "Admin", "User", UsersRole.Administrator);
            var targetUserId = Guid.NewGuid();
            var targetUser = new User(); 

            _userRepository
                .Setup(x => x.GetUserById(targetUserId))
                .Returns(targetUser);

            var result = _roleService.AssignRole(admin, targetUserId, UsersRole.ChiefEngineer);

            Assert.That(result, Is.False);

            _loggerService.Verify(
                x => x.Log(LogType.ERROR, "User with selected ID doesn't exist"),
                Times.Once
            );
        }

        [TearDown]
        public void TearDown()
        {
            _userRepository = null;
            _loggerService = null;
            _roleService = null;
        }
    }
}