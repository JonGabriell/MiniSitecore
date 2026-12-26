namespace MiniSitecore.Domain;

public enum FieldType
{
    SingleLineText,
    RichText,
    Image,
    Link
}

public sealed class TemplateField
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Name { get; set; }
    public FieldType Type { get; set; } = FieldType.SingleLineText;
    public bool IsRequired { get; set; }
}