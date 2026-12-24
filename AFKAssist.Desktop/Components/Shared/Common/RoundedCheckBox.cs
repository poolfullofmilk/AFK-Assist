using MudBlazor;

namespace AFKAssist.Desktop.Components.Shared.Common;

public sealed class RoundedCheckBox : MudCheckBox<bool>
{
    public RoundedCheckBox()
    {
        CheckedIcon = Icons.Material.Rounded.CheckBox;
        UncheckedIcon = Icons.Material.Rounded.CheckBoxOutlineBlank;
        Color = Color.Info;
        Dense = true;
    }
}
