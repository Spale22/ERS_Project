using Database.Database;
using Database.Repositories;
using Domain.Database;
using Domain.Repositories;
using Domain.Services;
using Domain.Models;
using Domain.Enumerations;
using Presentation.Authentication;
using Presentation.Menu;
using Presentation.Views;
using Services.AuthenticationServices;
using Services.LoggerServices;
using Services.PresentationServices;
using Services.LogisticCenterServices;
using Services.OrderServices;
using Services.PackagingServices;
using Services.ProductServices;
using Services.RoleServices;

namespace Application;

public class Program
{
    public static void Main(string[] args)
    {
        IDatabase database = new InMemoryDatabase();

        IRobotRepository robotRepository = new RobotRepository(database);
        IComponentRepository componentRepository = new ComponentRepository(database);
        ILogisticCenterRepository logisticCenterRepository = new LogisticCenterRepository(database);
        IContainerRepository containerRepository = new ContainerRepository(database);
        IOrderRepository orderRepository = new OrderRepository(database);
        ISalesCatalogRepository salesCatalogRepository = new SalesCatalogRepository(database);
        IUserRepository userRepository = new UserRepository(database);

        DatabaseSeeder.Seed(robotRepository, componentRepository, logisticCenterRepository, userRepository, containerRepository, salesCatalogRepository, orderRepository);

        ILoggerService loggerService = new FileLoggerService();
        IUserLoginService userLoginService = new UserLoginService(userRepository, loggerService);
        IUserRegistrationService userRegistrationService = new UserRegistrationService(userRepository, loggerService);

        UserLoginUI userLoginUI = new UserLoginUI(userLoginService);
        UserRegistrationUI userRegistrationUI = new UserRegistrationUI(userRegistrationService);
        AuthenticationMenu authMenu = new AuthenticationMenu(userLoginUI, userRegistrationUI);

        while (true)
        {
            User currentUser = new User();
            while (currentUser == null || currentUser.Id == Guid.Empty)

                currentUser = authMenu.DisplayAuthentication();

            Console.WriteLine($"\nLogged in as: {currentUser.UserName} ({currentUser.Role})");
            Console.WriteLine("----------------------------------------------");
            ILogisticsService logisticsService;
            if (currentUser.Role == UsersRole.ChiefEngineer)
                logisticsService = new AutomatedDistributionCenterService(loggerService, containerRepository);
            else
                logisticsService = new WarehouseLogisticService(loggerService, containerRepository);

            IComponentProductionService componentProductionService = new ComponentProductionService(componentRepository, loggerService);
            IRobotAssemblyService robotAssemblyService = new RobotAssemblyService(componentRepository, robotRepository, componentProductionService, loggerService);
            IPackagingService packagingService = new PackagingService(loggerService, robotAssemblyService, containerRepository, orderRepository, logisticCenterRepository, robotRepository);
            IOrderService orderService = new OrderService(orderRepository, robotRepository, logisticCenterRepository, loggerService, packagingService, logisticsService);
            IRoleService roleService = new RoleService(userRepository, loggerService);
            ISalesService salesService = new SalesService(orderRepository, salesCatalogRepository, loggerService);
            IAdminUserViewService adminUserViewService = new AdminUserViewService(userRepository, loggerService);

            OrderMenu orderMenu = new OrderMenu(orderService);
            SalesCatalogView salesCatalogView = new SalesCatalogView(salesService);
            RoleServiceView roleServiceView = new RoleServiceView(roleService);
            OrdersView ordersView = new OrdersView(salesService);
            Guid catalogId = DatabaseSeeder.GetDefaultCatalogId();

            AdminUserView adminUserView = new AdminUserView(adminUserViewService, roleServiceView);
            OperationalTechnicianView operationalTechnicianView = new OperationalTechnicianView(orderMenu, salesCatalogView, catalogId);
            ChiefEngineerView chiefEngineerView = new ChiefEngineerView(orderMenu, ordersView, salesCatalogView, catalogId);
            MainMenu mainMenu = new MainMenu(authMenu, adminUserView, operationalTechnicianView, chiefEngineerView);

            mainMenu.Run(ref currentUser);
        }
    }
}
