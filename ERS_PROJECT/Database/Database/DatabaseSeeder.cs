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
        (
             "RB-WELD-100",
             25000,
             RobotPurpose.Welding,
             RobotSize.Small,
             weldingModule.Id,
             powerSupply.Id,
             DateTime.Now
        );

        Robot r2 = new Robot
        (
             "RB-WELD-250",
             34000,
             RobotPurpose.Welding,
             RobotSize.Large,
             weldingModule.Id,
             hydraulicActuator.Id,
             DateTime.Now
        );

        Robot r3 = new Robot
        (
             "RB-ASSEMBLY-100",
             22000,
             RobotPurpose.Assembly,
             RobotSize.Small,
             controlUnit.Id,
             coolingSystem.Id,
             DateTime.Now
        );

        Robot r4 = new Robot
        (
             "RB-TRANSPORT-100",
             20000,
             RobotPurpose.Transport,
             RobotSize.Small,
             transportModule.Id,
             hydraulicActuator.Id,
             DateTime.Now
        );

        Robot r5 = new Robot
        (
             "RB-TRANSPORT-250",
             29000,
             RobotPurpose.Transport,
             RobotSize.Large,
             transportModule.Id,
             coolingSystem.Id,
             DateTime.Now
        );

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
            "Berlin Warehouse",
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
        userRepository.AddUser(technician1);
        userRepository.AddUser(technician2);

        SalesCatalog defaultCatalog = new SalesCatalog(
            GetDefaultCatalogId(),
            new List<Robot> { r1, r2, r3, r4, r5 }
        );

        salesCatalogRepository.AddSalesCatalog(defaultCatalog);
    }
}
