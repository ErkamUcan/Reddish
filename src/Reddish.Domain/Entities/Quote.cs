using Reddish.Domain.Common;

namespace Reddish.Domain.Entities;

public class Quote : BaseEntity
{
    public string Text { get; set; } = string.Empty;
    public string Author { get; set; } = string.Empty;
    public string Type { get; set; } = "General";
}