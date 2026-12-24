using Microsoft.AspNetCore.Components;

namespace AFKAssist.Desktop.Components.Shared.Common;

public sealed partial class InfoIcon
{
    [Parameter]
    public required string Text { get; set; }
}
