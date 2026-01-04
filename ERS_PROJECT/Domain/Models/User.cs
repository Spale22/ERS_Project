using Domain.Enumerations;

namespace Domain.Models
{
    public class User
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public UsersRole Role { get; set; } = UsersRole.Unknown;

        public User() { }

        public User(string username, string password, string name, string lastname, UsersRole role)
        {
            UserName = username;
            Password = password;
            Name = name;
            LastName = lastname;
            Role = role;
        }

    }
}
