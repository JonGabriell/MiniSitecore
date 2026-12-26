namespace MiniSitecore.Domain;

public enum ItemStatus
{
    Draft,
    Published
}

public sealed class ContentItem
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public Guid? ParentId { get; set; }
    public required Guid TemplateId { get; set; }
    public required string Name { get; set; }
    public required string Path { get; set; }
    public ItemStatus Status { get; set; } = ItemStatus.Draft;
    public Dictionary<string, string> FieldValues { get; init; } = [];
    public DateTime UpdatedAtUtc { get; set; } = DateTime.UtcNow;
}