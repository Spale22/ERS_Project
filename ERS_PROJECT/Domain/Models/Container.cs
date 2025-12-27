using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Domain.Enumerations;

namespace Domain.Models
{
    public class Container
    {
        private readonly List<Guid> _robotIds = new();
        private Guid Id { get; }
        private string Label { get; }
        private string DestinationAddress { get; }
        private Guid LogisticCenterId { get; }
        private IReadOnlyCollection<Guid> RobotIds => _robotIds.AsReadOnly();
        private ContainerStatus ContainerStatus { get; set; }

        private Container()
        {
            Id = Guid.Empty;
            Label = string.Empty;
            DestinationAddress = string.Empty;
            LogisticCenterId = Guid.Empty;
            ContainerStatus = ContainerStatus.Ready;
        }

        public Container(List<Guid> robotIds, Guid id, string label, string destinationAddress, 
                         Guid logisticCenterId, ContainerStatus containerStatus)
        {
            Id = id;
            Label = label;
            DestinationAddress = destinationAddress;
            LogisticCenterId = logisticCenterId;
            ContainerStatus = containerStatus;
        }
    }
}
