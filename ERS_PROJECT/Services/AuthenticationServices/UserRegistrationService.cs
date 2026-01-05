using Domain.Models;
using Domain.Repositories;
using Domain.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.AuthenticationServices;

public class UserRegistrationService : IUserRegistrationService
{
    IUserRepository userRepository;

    public UserRegistrationService(IUserRepository repository)
    {
        userRepository = repository;
    }

    public (bool, User) Registration(User newUser)
    {
        User existing = userRepository.GetUserByUserName(newUser.UserName);
        if (newUser.UserName == existing.UserName)
            return (false, new User());

        bool added = userRepository.AddUser(newUser);

        if (!added)
            return (false, new User());

        return (true, newUser);
    }
}
