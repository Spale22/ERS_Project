using Domain.Models;

namespace Domain.Services;

public interface IUserLoginService
{
    public (bool, User) Login(string username, string password);
}
