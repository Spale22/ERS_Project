namespace Domain.Models;

public class LogisticCenter
{
    public Guid Id { get; set; } = Guid.Empty;
    public string Name { get; set; } = string.Empty;
    public string StorageZone { get; set; } = string.Empty;
    public int Capacity { get; set; } = 0;
    public List<Guid> ContainerIds { get; set; } = new();

    public LogisticCenter() { }
    public LogisticCenter(string name, string storageZone, int capacity)
    {
        Id = Guid.NewGuid();
        Name = name;
        StorageZone = storageZone;
        Capacity = capacity;
    }
}
