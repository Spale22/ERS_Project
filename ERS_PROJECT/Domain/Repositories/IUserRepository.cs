using Domain.Models;

namespace Domain.Repositories;

public interface IUserRepository
{
    public bool AddUser(User user);
    public bool UpdateUser(Guid userId, User newUser);
    public bool DeleteUser(Guid userId);
    public User GetUserById(Guid userId);
    public User GetUserByUserName(string username);
    public IEnumerable<User> GetAllUsers();
}
