using Domain.Models;

namespace Domain.Services;

public interface IAdminUserViewService
{
    public IEnumerable<User> GetAllActiveUsers();
}
