using Domain.Models;

namespace Domain.Services;

public interface IUserRegistrationService
{
    public (bool, User) Registration(User newUser);
}
