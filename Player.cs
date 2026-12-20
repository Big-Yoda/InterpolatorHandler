namespace ink.Interpolation;

public class Player
{
    private ink.Widget Widget;
    private ink.anim.PlaybackOptions Options = new ink.anim.PlaybackOptions();
    private bool ClearOptionsAfterUse = false;
    public Player(ink.Widget widget)
    {
        Widget = widget;
    }

    public void SetAnimationOptions(ink.anim.PlaybackOptions options, bool clearAfterUse = false)
    {
        Options = options;
        ClearOptionsAfterUse = clearAfterUse;
    }

    public void ClearAnimationOptions()
    {
        Options = new ink.anim.PlaybackOptions();
        ClearOptionsAfterUse = false;
    }

    public Proxy? Play(ink.Interpolation.Interpolations animation)
    {
        Proxy proxy = new Proxy();
        ink.anim.Definition Definition = new ink.anim.Definition();
        Definition.AddInterpolator(animation.InternalInterpolator);
        proxy.Bind(this.Widget.PlayAnimationWithOptions(Definition, Options));
        if (ClearOptionsAfterUse) ClearAnimationOptions();
        return proxy;
    }

    public Proxy? Play(List<ink.Interpolation.Interpolations> animations)
    {
        Proxy proxy = new Proxy();
        ink.anim.Definition Definition = new ink.anim.Definition();
        for (int i = 0; i < animations.Count(); i++)
        {
            Definition.AddInterpolator(animations[i].InternalInterpolator);
        }
        proxy.Bind(this.Widget.PlayAnimationWithOptions(Definition, Options));
        if (ClearOptionsAfterUse) ClearAnimationOptions();
        return proxy;
    }

    public Proxy? Play(ink.Interpolation.Interpolations[] animations)
    {
        Proxy proxy = new Proxy();
        ink.anim.Definition Definition = new ink.anim.Definition();
        for (int i = 0; i < animations.Count(); i++)
        {
            Definition.AddInterpolator(animations[i].InternalInterpolator);
        }
        proxy.Bind(this.Widget.PlayAnimationWithOptions(Definition, Options));
        if (ClearOptionsAfterUse) ClearAnimationOptions();
        return proxy;
    }

    public Proxy? Play(ink.Interpolation.Interpolations animation1, ink.Interpolation.Interpolations animation2)
    {
        Proxy proxy = new Proxy();
        ink.anim.Definition Definition = new ink.anim.Definition();
        Definition.AddInterpolator(animation1.InternalInterpolator);
        Definition.AddInterpolator(animation2.InternalInterpolator);
        proxy.Bind(this.Widget.PlayAnimationWithOptions(Definition, Options));
        if (ClearOptionsAfterUse) ClearAnimationOptions();
        return proxy;
    }
}
