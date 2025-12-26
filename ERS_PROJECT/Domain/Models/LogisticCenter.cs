namespace Domain.Models;

public class LogisticCenter
{
    private readonly List<Guid> _containerIds = new();
    public Guid Id { get; }
    public string Name { get; }
    public string StorageZone { get; }
    public int Capacity { get; }
    public IReadOnlyCollection<Guid> ContainerIds => _containerIds.AsReadOnly();
    private LogisticCenter()
    {
        Id = Guid.Empty;
        Name = string.Empty;
        StorageZone = string.Empty;
        Capacity = 0;
    }
    private LogisticCenter(string name, string storageZone, int capacity)
    {
        Id = Guid.NewGuid();
        Name = name;
        StorageZone = storageZone;
        Capacity = capacity;
    }
}
