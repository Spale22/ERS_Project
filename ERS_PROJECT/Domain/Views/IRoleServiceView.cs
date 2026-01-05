using Domain.Models;

namespace Domain.Views;

public interface IRoleServiceView
{
    public void DisplayRoleAssignmentMenu(User loggedUser);
}
