using Domain.Enumerations;
using Domain.Models;
using NUnit.Framework;

namespace Tests.Domain
{
    [TestFixture]
    public class UserTests
    {
        [Test]
        [TestCase("marko_m", "password123", "Marko", "Milanovic", UsersRole.Administrator)]
        [TestCase("milica_a", "securePass", "Milica", "Andjelkovic", UsersRole.ChiefEngineer)]
        [TestCase("andrej_s", "myPass456", "Andrej", "Simic", UsersRole.OperationalTechnician)]
        public void Constructor_ValidParameters_CreatesUserCorrectly(string username, string password, string name, string lastname, UsersRole role)
        {
            User user = new(username, password, name, lastname, role);

            Assert.That(user, Is.Not.Null);
            Assert.That(user.Id, Is.Not.EqualTo(Guid.Empty));
            Assert.That(user.UserName, Is.EqualTo(username));
            Assert.That(user.Password, Is.EqualTo(password));
            Assert.That(user.Name, Is.EqualTo(name));
            Assert.That(user.LastName, Is.EqualTo(lastname));
            Assert.That(user.Role, Is.EqualTo(role));
        }

        [Test]
        public void DefaultConstructor_CreatesUserWithDefaultValues()
        {
            User user = new();

            Assert.That(user, Is.Not.Null);
            Assert.That(user.Id, Is.EqualTo(Guid.Empty));
            Assert.That(user.UserName, Is.EqualTo(string.Empty));
            Assert.That(user.Password, Is.EqualTo(string.Empty));
            Assert.That(user.Name, Is.EqualTo(string.Empty));
            Assert.That(user.LastName, Is.EqualTo(string.Empty));
            Assert.That(user.Role, Is.EqualTo(UsersRole.Unknown));
        }

        [Test]
        public void Constructor_GeneratesUniqueIds()
        {
            User user1 = new("user1", "pass1", "First", "User", UsersRole.Administrator);
            User user2 = new("user2", "pass2", "Second", "User", UsersRole.ChiefEngineer);

            Assert.That(user1.Id, Is.Not.EqualTo(user2.Id));
        }
    }
}