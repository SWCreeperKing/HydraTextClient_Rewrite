using System;
using Godot;

namespace HydraTextClient.Scripts.Utility.UIHelpers;

public partial class ScrollFix : ScrollContainer
{
    [Export] private Control ContentContainer;
    private ScrollBar ScrollBar;
    private bool StickToBottom = true;

    public override void _Ready()
    {
        ScrollBar = GetVScrollBar();

        ScrollBar.Changed += () =>
        {
            if (!StickToBottom) return;
            CallDeferred("ScrollToBottom");
        };

        ScrollBar.ValueChanged += _ => StickToBottom = ScrollVertical >= ScrollBar.MaxValue - ScrollBar.Page - 1;
    }

    public void ScrollToBottom() => ScrollVertical = (int)Math.Ceiling(ScrollBar.MaxValue);
}