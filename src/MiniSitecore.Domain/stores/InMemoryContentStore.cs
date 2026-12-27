namespace MiniSitecore.Domain;

public sealed class InMemoryContentStore
{
    public List<Template> Templates { get; } = [];
    public List<ContentItem> Items { get; } = [];

    public InMemoryContentStore()
    {
        Seed();
    }

    private void Seed()
    {
        var pageTemplate = new Template
        {
            Name = "LandingPage",
            Category = "Page",
            Fields =
            [
                new TemplateField { Name = "Title", Type = FieldType.SingleLineText, IsRequired = true },
                new TemplateField { Name = "Subtitle", Type = FieldType.RichText }
            ]
        };

        var bannerTemplate = new Template
        {
            Name = "HeroBanner",
            Category = "Component",
            Fields =
            [
                new TemplateField { Name = "Headline", Type = FieldType.SingleLineText, IsRequired = true },
                new TemplateField { Name = "ImageUrl", Type = FieldType.Image }
            ]
        };

        Templates.AddRange([pageTemplate, bannerTemplate]);

        var home = new ContentItem
        {
            TemplateId = pageTemplate.Id,
            Name = "Home",
            Path = "/sitecore/content/home",
            Status = ItemStatus.Published,
            FieldValues = new Dictionary<string, string>
            {
                ["Title"] = "Bem-vindo ao MiniSitecore",
                ["Subtitle"] = "Simulação de árvore headless em memória."
            }
        };

        var heroBanner = new ContentItem
        {
            ParentId = home.Id,
            TemplateId = bannerTemplate.Id,
            Name = "Hero Banner",
            Path = "/sitecore/content/home/hero-banner",
            Status = ItemStatus.Draft,
            FieldValues = new Dictionary<string, string>
            {
                ["Headline"] = "Conteúdo em rascunho (Draft)",
                ["ImageUrl"] = "/assets/hero-draft.png"
            }
        };

        Items.AddRange([home, heroBanner]);
    }

    public ContentItem? GetByPath(string path) =>
        Items.FirstOrDefault(item => string.Equals(item.Path, path, StringComparison.OrdinalIgnoreCase));

    public IReadOnlyList<ContentItem> GetChildren(Guid parentId) =>
        Items.Where(item => item.ParentId == parentId).ToList();
}