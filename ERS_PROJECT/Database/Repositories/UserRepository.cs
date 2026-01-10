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
        catch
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
        catch
        {
            return false;
        }
    }

    public User GetUserById(Guid id)
    {
        try
        {
            return db.Tables.UsersTable.GetValueOrDefault(id) ?? new User();
        }
        catch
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
        catch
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
        catch
        {
            return false;
        }
    }

    public User GetUserByUserName(string username)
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
        catch
        {
            return new User();
        }
    }
}
