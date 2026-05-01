using KunToolbox.Models;

namespace KunToolbox.Services;

public class SearchService
{
    public IEnumerable<ToolItem> Filter(IEnumerable<ToolItem> items, string keyword)
    {
        if (string.IsNullOrWhiteSpace(keyword))
            return items.Where(i => !i.Hidden);

        keyword = keyword.Trim().ToLowerInvariant();

        return items.Where(i =>
            !i.Hidden &&
            (
                (i.Name ?? "").ToLowerInvariant().Contains(keyword) ||
                (i.Description ?? "").ToLowerInvariant().Contains(keyword) ||
                (i.Path ?? "").ToLowerInvariant().Contains(keyword) ||
                (i.Type ?? "").ToLowerInvariant().Contains(keyword)
            )
        );
    }
}
