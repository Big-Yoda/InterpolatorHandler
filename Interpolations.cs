namespace ink.Interpolation;

public class Interpolations
{
    public float Duration = 1f;
    public float StartDelay = 0f;
    public ink.anim.InterpolationType Type = ink.anim.InterpolationType.Linear;
    public ink.anim.InterpolationMode Mode = ink.anim.InterpolationMode.EasyInOut;
    public ink.anim.InterpolationDirection Direction = ink.anim.InterpolationDirection.FromTo;
    public ink.anim.Interpolator InternalInterpolator;
    public bool RelativeDuration = false;
    public bool IsAdditive = false;
    
    public Interpolations() {}

    public void SetDuration(float duration = 1f)
    {
        Duration = duration;
        InternalInterpolator.SetDuration(Duration);
    }

    public void SetStartDelay(float startDelay = 0f)
    {
        StartDelay = startDelay;
        InternalInterpolator.SetStartDelay(StartDelay);
    }

    public void SetType(ink.anim.InterpolationType type = ink.anim.InterpolationType.Linear)
    {
        Type = type;
        InternalInterpolator.SetType(Type);
    }

    public void SetMode(ink.anim.InterpolationMode mode = ink.anim.InterpolationMode.EasyInOut)
    {
        Mode = mode;
        InternalInterpolator.SetMode(Mode);
    }

    public void SetDirection(ink.anim.InterpolationDirection direction = ink.anim.InterpolationDirection.FromTo)
    {
        Direction = direction;
        InternalInterpolator.SetDirection(Direction);
    }

    public void SetRelativeDuration(bool relativeDuration = false)
    {
        RelativeDuration = relativeDuration;
        InternalInterpolator.SetUseRelativeDuration(RelativeDuration);
    }

    public void SetAdditive(bool additive = false)
    {
        IsAdditive = additive;
        InternalInterpolator.SetIsAdditive(IsAdditive);
    }
}
