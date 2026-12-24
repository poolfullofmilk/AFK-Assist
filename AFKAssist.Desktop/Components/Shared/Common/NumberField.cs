using Microsoft.AspNetCore.Components.Rendering;
using MudBlazor;

namespace AFKAssist.Desktop.Components.Shared.Common;

public sealed class NumberField : MudNumericField<int>
{
    public NumberField()
    {
        Variant = Variant.Outlined;
        Margin = Margin.Dense;
        Immediate = true;
        Min = 0;
    }

    protected override void OnParametersSet()
    {
        base.OnParametersSet();
        UserAttributes = new Dictionary<string, object?>(UserAttributes)
        {
            [nameof(MudInput<>.NumericUpIcon)] = Icons.Material.Rounded.KeyboardArrowUp,
            [nameof(MudInput<>.NumericDownIcon)] = Icons.Material.Rounded.KeyboardArrowDown,
        };
    }

    protected override void BuildRenderTree(RenderTreeBuilder builder)
    {
        builder.OpenElement(0, "div");
        builder.AddAttribute(1, "class", LimitClass);
        builder.OpenRegion(2);
        base.BuildRenderTree(builder);
        builder.CloseRegion();
        builder.CloseElement();
    }

    private string LimitClass
    {
        get
        {
            var isAtMinimum = ReadValue <= Min;
            var isAtMaximum = ReadValue >= Max;
            return $"number-field{(isAtMinimum ? " at-min" : "")}{(isAtMaximum ? " at-max" : "")}";
        }
    }
}
