using Domain.Database;
using Domain.Models;
using Domain.Repositories;

namespace Database.Repositories;

public class UserRepository : IUserRepository
{
    IDatabase db;

    public UserRepository(IDatabase database)
    {
        db = database;
    }
    public bool AddUser(User user)
    {
        try
        {
            return db.Tables.UsersTable.TryAdd(user.Id, user);
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    public bool DeleteUser(Guid id)
    {
        try
        {
            return db.Tables.UsersTable.Remove(id);
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    public User GetUserById(Guid id)
    {
        try
        {
            return db.Tables.UsersTable.GetValueOrDefault(id);
        }
        catch (Exception ex)
        {
            return new User();
        }
    }

    public IEnumerable<User> GetAllUsers()
    {
        try
        {
            return db.Tables.UsersTable.Values.ToList();
        }
        catch (Exception ex)
        {
            return new List<User>();
        }
    }

    public bool UpdateUser(Guid id, User newUser)
    {
        try
        {
            if (!db.Tables.UsersTable.ContainsKey(id))
                return false;
            db.Tables.UsersTable[id] = newUser;
            return true;
        }
        catch (Exception ex)
        {
            return false;
        }
    }

    User IUserRepository.GetUserByUserName(string username)
    {
        try
        {
            foreach (User user in db.Tables.UsersTable.Values)
            {
                if (user.UserName == username)
                    return user;
            }
            return new User();
        }
        catch (Exception ex)
        {
            return new User();
        }
    }
}
