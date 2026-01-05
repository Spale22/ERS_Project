using Domain.Models;
using Domain.Repositories;
using Domain.Services;

namespace Services.PresentationServices;

public class AdminUserViewService : IAdminUserViewService
{
    IUserRepository repo;

    public AdminUserViewService(IUserRepository userRepository)
    {
        repo = userRepository;
    }
    public IEnumerable<User> GetAllActiveUsers()
    {
        try
        {
            return repo.GetAllUsers();
        }
        catch (Exception)
        {
            return new List<User>();
        }
    }
}
