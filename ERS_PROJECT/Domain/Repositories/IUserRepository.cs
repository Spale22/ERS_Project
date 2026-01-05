using Domain.Models;

namespace Domain.Repositories;

public interface IUserRepository
{
    public bool AddUser(User user);
    public bool UpdateUser(Guid id, User newUser);
    public bool DeleteUser(Guid id);
    public User GetUserById(Guid id);
    public User GetUserByUserName(string username);
    public IEnumerable<User> GetAllUsers();
}
