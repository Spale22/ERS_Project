using Domain.Database;
using Domain.Models;
using Domain.Repositories;

namespace Database.Repositories;

public class UserRepository : IUserRepository
{
    private readonly IDatabase db;

    public UserRepository(IDatabase database)
    {
        db = database;
    }

    public bool AddUser(User user)
    {
        if (user == null)
            return false;

        if (db.Tables.Users.Any(u => u.Id == user.Id))
            return false;

        db.Tables.Users.Add(user);
        return true;
    }

    public bool DeleteUser(Guid userId)
    {
        for (int i = 0; i < db.Tables.Users.Count; i++)
        {
            if (db.Tables.Users[i].Id == userId)
                return db.Tables.Users.Remove(db.Tables.Users[i]);
        }

        return false;
    }

    public User GetUserById(Guid userId)
    {
        return db.Tables.Users.FirstOrDefault(u => u.Id == userId) ?? new User();
    }

    public IEnumerable<User> GetAllUsers()
    {
        return db.Tables.Users;
    }

    public bool UpdateUser(Guid userId, User newUser)
    {
        if (newUser == null)
            return false;

        for (int i = 0; i < db.Tables.Users.Count; i++)
        {
            if (db.Tables.Users[i].Id == userId)
            {
                db.Tables.Users[i] = newUser;
                return true;
            }
        }

        return false;
    }

    public User GetUserByUserName(string username)
    {
        return db.Tables.Users.FirstOrDefault(u => u.UserName == username) ?? new User();
    }
}