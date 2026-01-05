using Database.Database;
using Database.Repositories;
using Domain.Database;
using Domain.Repositories;
using Domain.Services;
using Domain.Views;
using Presentation.Menu;
using Presentation.Views;
using Services.PresentationServices;

namespace Application;

public class Program
{
    public static void Main(string[] args)
    {
        IDatabase database = new InMemoryDatabase();

        ISalesCatalogRepository catalogRepository = new SalesCatalogRepository(database);
        ISalesCatalogViewService catalogViewService = new SalesCatalogViewService(catalogRepository);
        ISalesCatalogView catalogView = new SalesCatalogView(catalogViewService);
        catalogView.DisplayCatalog(Guid.NewGuid());

        IUserRepository userRepository = new UserRepository(database);
        IAdminUserViewService adminUserViewService = new AdminUserViewService(userRepository);
        IAdminUserView adminUserView = new AdminUserView(adminUserViewService);
        adminUserView.DisplayListOfActiveUsers();

        IOrderRepository orderRepository = new OrderRepository(database);
        IOrderService orderService = new OrderService(orderRepository);
        OrderMenu orderMenu = new OrderMenu(orderService);
    }
}