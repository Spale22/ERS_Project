using Domain.Enumerations;
using Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Services;

public interface IRobotAssemblyService
{
    public Robot StartAssembly(Robot robot);
    public IEnumerable<Robot> GetAssembledRobots(Robot robot, int numberOfUnits);
}
