using Godot;

namespace HydraTextClient.Scripts.Utility.UIHelpers;

public partial class ScrollFix : ScrollContainer
{
    [Export] private Control ContentContainer;
    private ScrollBar ScrollBar;
    private bool IsAtBottom = true;
    private bool ChildChanged;

    public override void _Ready()
    {
        ContentContainer.ChildEnteredTree += _ => ChildChanged = true;
        ContentContainer.ChildExitingTree += _ => ChildChanged = true;

        ScrollBar = GetVScrollBar();

        ScrollBar.Changed += () =>
        {
            if (!IsAtBottom || ChildChanged) return;
            ScrollToBottom();
        };
    }

    public override void _Process(double delta)
    {
        if (!IsVisibleInTree()) return;
        var isScrollAtBottom = ScrollBar.Value >= ScrollBar.MaxValue - Size.Y;
        if (IsAtBottom && ChildChanged) ScrollToBottom();
        if (isScrollAtBottom && ChildChanged) ScrollToBottom();
        if (ChildChanged) return;
        IsAtBottom = isScrollAtBottom;
    }

    public void ScrollToBottom()
    {
        ScrollVertical = (int)ScrollBar.MaxValue;
        ChildChanged = false;
        IsAtBottom = true;
    }
}