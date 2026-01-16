using Domain.Enumerations;
using Domain.Models;
using Domain.Repositories;

namespace Database.Database;

public static class DatabaseSeeder
{
    public static Guid GetDefaultCatalogId() => Guid.Parse("00000000-0000-0000-0000-000000000000");
    public static void Seed(
        IRobotRepository robotRepository,
        IComponentRepository componentRepository,
        ILogisticCenterRepository logisticCenterRepository,
        IUserRepository userRepository,
        IContainerRepository containerRepository,
        ISalesCatalogRepository salesCatalogRepository,
        IOrderRepository orderRepository)
    {
        Component weldingModule = new Component(
            "WeldingModule",
            0.010,
            "Steel",
            "Germany",
            ComponentStatus.Tested
        );

        Component controlUnit = new Component(
            "ControlUnit",
            0.008,
            "Aluminium",
            "Japan",
            ComponentStatus.Tested
        );

        Component transportModule = new Component(
            "TransportModule",
            0.012,
            "Composite",
            "USA",
            ComponentStatus.Tested
        );

        Component powerSupply = new Component(
            "PowerSupply",
            0.014,
            "Copper",
            "Sweden",
            ComponentStatus.Tested
        );

        Component hydraulicActuator = new Component(
            "HydraulicActuator",
            0.028,
            "Steel",
            "Italy",
            ComponentStatus.Produced
        );

        Component coolingSystem = new Component(
            "CoolingSystem",
            0.007,
            "Aluminium",
            "Canada",
            ComponentStatus.Tested
        );

        componentRepository.AddComponent(weldingModule);
        componentRepository.AddComponent(controlUnit);
        componentRepository.AddComponent(transportModule);
        componentRepository.AddComponent(powerSupply);
        componentRepository.AddComponent(hydraulicActuator);
        componentRepository.AddComponent(coolingSystem);

        Robot r1 = new Robot
        {
            Model = "RB-WELD-100",
            Purpose = RobotPurpose.Welding,
            Payload = RobotSize.Small,
            KeyComponentId = weldingModule.Id,
            SecondaryComponentId = powerSupply.Id,
            FinalAssemblyDate = DateTime.Now,
            Price = 25000
        };

        Robot r2 = new Robot
        {
            Model = "RB-WELD-250",
            Purpose = RobotPurpose.Welding,
            Payload = RobotSize.Large,
            KeyComponentId = weldingModule.Id,
            SecondaryComponentId = hydraulicActuator.Id,
            FinalAssemblyDate = DateTime.Now,
            Price = 34000
        };

        Robot r3 = new Robot
        {
            Model = "RB-ASSEMBLY-100",
            Purpose = RobotPurpose.Assembly,
            Payload = RobotSize.Small,
            KeyComponentId = controlUnit.Id,
            SecondaryComponentId = coolingSystem.Id,
            FinalAssemblyDate = DateTime.Now,
            Price = 22000
        };

        Robot r4 = new Robot
        {
            Model = "RB-TRANSPORT-100",
            Purpose = RobotPurpose.Transport,
            Payload = RobotSize.Small,
            KeyComponentId = transportModule.Id,
            SecondaryComponentId = hydraulicActuator.Id,
            FinalAssemblyDate = DateTime.Now,
            Price = 20000
        };

        Robot r5 = new Robot
        {
            Model = "RB-TRANSPORT-250",
            Purpose = RobotPurpose.Transport,
            Payload = RobotSize.Large,
            KeyComponentId = transportModule.Id,
            SecondaryComponentId = coolingSystem.Id,
            FinalAssemblyDate = DateTime.Now,
            Price = 29000
        };

        robotRepository.AddRobot(r1);
        robotRepository.AddRobot(r2);
        robotRepository.AddRobot(r3);
        robotRepository.AddRobot(r4);
        robotRepository.AddRobot(r5);

        LogisticCenter lc1 = new LogisticCenter(
            "Stuttgart Central",
            "Zone A",
            20
        );

        LogisticCenter lc2 = new LogisticCenter(
            "Munich Hub",
            "Zone B",
            15
        );

        LogisticCenter lc3 = new LogisticCenter(
            "Berlin Storage",
            "Zone C",
            10
        );

        logisticCenterRepository.AddLogisticCenter(lc1);
        logisticCenterRepository.AddLogisticCenter(lc2);
        logisticCenterRepository.AddLogisticCenter(lc3);

        User admin = new User(
            "admin",
            "admin123",
            "Ana",
            "Admin",
            UsersRole.Administrator
    );

        User chiefEngineer = new User(
            "chief.eng",
            "eng123",
            "Marko",
            "Petrovic",
            UsersRole.ChiefEngineer
        );

        User technician1 = new User(
            "tech.op1",
            "tech123",
            "Jovan",
            "Ilic",
            UsersRole.OperationalTechnician
        );

        User technician2 = new User(
            "tech.op2",
            "tech456",
            "Milica",
            "Stojanovic",
            UsersRole.OperationalTechnician
        );

        userRepository.AddUser(admin);
        userRepository.AddUser(chiefEngineer);
        userRepository.AddUser (technician1);
        userRepository.AddUser (technician2);

        SalesCatalog defaultCatalog = new SalesCatalog(
            GetDefaultCatalogId(),
            new List<Robot> { r1, r2, r3, r4, r5 }
        );

        salesCatalogRepository.AddSalesCatalog(defaultCatalog);
    }
}
