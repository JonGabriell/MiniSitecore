namespace MiniSitecore.Domain;

public sealed class Template
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public string Category { get; set; } = "Component";
    public List<TemplateField> Fields { get; init; } = [];
    public DateTime CreatedAtUtc { get; init; } = DateTime.UtcNow;
}
