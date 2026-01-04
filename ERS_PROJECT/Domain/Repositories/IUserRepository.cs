using Domain.Models;

namespace Domain.Repositories;

public interface IUserRepository
{
    public bool AddUser(User user);
    public bool UpdateUser(Guid id, User user);
    public bool DeleteUser(Guid id);
    public User GetUserById(Guid id);
}
