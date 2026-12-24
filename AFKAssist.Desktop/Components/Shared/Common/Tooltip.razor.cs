using Microsoft.AspNetCore.Components;

namespace AFKAssist.Desktop.Components.Shared.Common;

public sealed partial class Tooltip
{
    [Parameter]
    public required string Text { get; set; }

    [Parameter]
    public required RenderFragment ChildContent { get; set; }

    [Parameter]
    public required string RootClass { get; set; }
}
