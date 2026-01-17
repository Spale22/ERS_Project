using Domain.Enumerations;
using Domain.Models;
using Presentation.Authentication;
using Presentation.Views;

namespace Presentation.Menu;

public class MainMenu
{
    private readonly AdminUserView adminUserView;
    private readonly OperationalTechnicianView operationalTechnicianView;
    private readonly ChiefEngineerView chiefEngineerView;

    public MainMenu(AdminUserView _adminUserView, OperationalTechnicianView _operationalTechnicianView, ChiefEngineerView _chiefEngineerView)
    {
        adminUserView = _adminUserView;
        operationalTechnicianView = _operationalTechnicianView;
        chiefEngineerView = _chiefEngineerView;
    }

    public void Run(ref User currentUser)
    {
        if (currentUser.Role == UsersRole.ChiefEngineer)
            chiefEngineerView.DisplayMainMenuForChiefEngineer(ref currentUser);
        else if (currentUser.Role == UsersRole.OperationalTechnician)
            operationalTechnicianView.DisplayMainMenuForOperationalTechnician(ref currentUser);
        else if (currentUser.Role == UsersRole.Administrator)
            adminUserView.DisplayAdminMenu(ref currentUser);
        else
        {
            Console.WriteLine("Unknown role. Logging out.");
            Console.WriteLine("==============================================\n");
            currentUser = new User();
        }
    }
}
