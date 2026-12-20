using System;
using Godot;

namespace HydraTextClient.Scripts.Utility.UIHelpers;

public partial class ScrollFix : ScrollContainer
{
    private ScrollBar ScrollBar;
    private bool StickToBottom = true;
    private bool UpdateScrollToBottom;

    public override void _Ready()
    {
        ScrollBar = GetVScrollBar();

        ScrollBar.Changed += () =>
        {
            if (!StickToBottom) return;
            UpdateScrollToBottom = true;
        };

        ScrollBar.ValueChanged += _ => StickToBottom = ScrollVertical >= ScrollBar.MaxValue - ScrollBar.Page - 1;
    }

    public override void _Process(double delta)
    {
        if (!UpdateScrollToBottom) return;
        UpdateScrollToBottom = false;
        ScrollToBottom();
    }

    public void ScrollToBottom() => ScrollVertical = (int)Math.Ceiling(ScrollBar.MaxValue);
}