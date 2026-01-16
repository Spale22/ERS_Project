using Domain.Enumerations;
using Domain.Models;
using Presentation.Authentication;
using Presentation.Views;

namespace Presentation.Menu;

public class MainMenu
{
    private readonly AuthenticationMenu authMenu;
    private readonly AdminUserView adminUserView;
    private readonly OperationalTechnicianView operationalTechnicianView;
    private readonly ChiefEngineerView chiefEngineerView;

    public MainMenu(AuthenticationMenu authenticationMenu, AdminUserView adminUserView, OperationalTechnicianView operationalTechnicianView, ChiefEngineerView chiefEngineerView)
    {
        this.authMenu = authenticationMenu;
        this.adminUserView = adminUserView;
        this.operationalTechnicianView = operationalTechnicianView;
        this.chiefEngineerView = chiefEngineerView;
    }

    public void Run()
    {
        User currentUser = new User();

        while (true)
        {
           if(currentUser == null || currentUser.Id == Guid.Empty)
                currentUser = authMenu.DisplayAuthentication();

            Console.WriteLine($"\nLogged in as: {currentUser.UserName} ({currentUser.Role})");
            Console.WriteLine("\n----------------------------------------------");

            if (currentUser.Role == UsersRole.ChiefEngineer)
                chiefEngineerView.DisplayMainMenuForChiefEngineer(ref currentUser);
            else if (currentUser.Role == UsersRole.OperationalTechnician)
                operationalTechnicianView.DisplayMainMenuForOperationalTechnician(ref currentUser);
            else if (currentUser.Role == UsersRole.Administrator)
                adminUserView.DisplayAdminMenu(ref currentUser);
            else
            {
                Console.WriteLine("Unknown role. Logging out.");
                Console.WriteLine("\n----------------------------------------------");
                currentUser = new User();
            }
        }
    }
}
