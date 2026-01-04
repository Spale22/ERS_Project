using Domain.Enumerations;

namespace Domain.Models;

public class Container
{
    public Guid Id { get; set; }
    public string Label { get; set; }
    public string DestinationAddress { get; set; }
    public Guid LogisticCenterId { get; set; }
    public List<Guid> RobotIds { get; set; } = new();
    public ContainerStatus ContainerStatus { get; set; }

    private Container()
    {
        Id = Guid.Empty;
        Label = string.Empty;
        DestinationAddress = string.Empty;
        LogisticCenterId = Guid.Empty;
        ContainerStatus = ContainerStatus.Unknown;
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
