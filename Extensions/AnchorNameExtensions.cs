using Umbraco.Cms.Core.Models.PublishedContent;
using Umbraco.Extensions;

public static class AnchorNameExtensions
{
    public static string AnchorName(this IPublishedElement content)
        => content?.Value<string>("anchorName") ?? string.Empty;
}
