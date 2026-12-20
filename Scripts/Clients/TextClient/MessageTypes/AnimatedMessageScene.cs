using Godot;
using HydraTextClient.Scripts.Utility.Loaders;

namespace HydraTextClient.Scripts.Clients.TextClient.MessageTypes;

public abstract partial class AnimatedMessageScene : MessageScene
{
    public const string TextAnimationLength = "TextClient/TextAnimationLength";

    public IPrintableObj[] CompiledMessage;
    public IPrintableObj[] CompiledNameMessage;
    private bool StopUpdating;
    private double Timer;
    private Vector2 EndSize;
    private Tween Tween;
    private bool RunAnimation;

    public override void _Ready() => SetupMessage(true);

    public override void _Process(double delta)
    {
        base._Process(delta);
        if (!RunAnimation) return;
        RunAnimation = false;
        if (!IsVisibleInTree())
        {
            Message.OffsetTransformPosition = Vector2.Zero;
            Message.Modulate = Message.Modulate with {A = 1};
            return;
        } 
        Tween = CreateTween();
        Tween.SetTrans(Tween.TransitionType.Bounce).SetEase(Tween.EaseType.Out);
        Tween.TweenProperty(Message, "offset_transform_position", Vector2.Zero, SaveType<double>.Load(TextAnimationLength, 1.5f))
             .From(new Vector2(Message.Size.X * 2, 0));
        Tween.Parallel().TweenProperty(Message, "modulate:a", 1, 0);
    }

    public void RunBounceAnimation() => RunAnimation = true;
}