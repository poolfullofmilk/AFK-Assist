using Microsoft.AspNetCore.Components;

namespace AFKAssist.Desktop.Components.Shared.Common;

public sealed partial class Header
{
    [Parameter]
    public required string Title { get; set; }

    [Parameter]
    public RenderFragment? TitleContent { get; set; }

    [Parameter]
    public RenderFragment? ChildContent { get; set; }

    [Parameter]
    public string? Class { get; set; }
}
