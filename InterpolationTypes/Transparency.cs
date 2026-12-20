namespace ink.Interpolation;

public class Transparency : Interpolations
{

    private float Start;
    private float End;

    public Transparency(float start,
        float end,
        float duration = 1f,
        float startDelay = 0f,
        ink.anim.InterpolationType type = ink.anim.InterpolationType.Linear,
        ink.anim.InterpolationMode mode = ink.anim.InterpolationMode.EasyInOut,
        ink.anim.InterpolationDirection direction = ink.anim.InterpolationDirection.FromTo,
        bool useRelativeDuration = false,
        bool isAdditive = false)
    {
        Start = start;
        End = end;
        this.Duration = duration;
        this.StartDelay = startDelay;
        this.Type = type;
        this.Mode = mode;
        this.Direction = direction;
        this.RelativeDuration = useRelativeDuration;
        this.IsAdditive = isAdditive;
        Create();
    }

    public void SetStartValue(float start)
    {
        Start = start;
        (this.InternalInterpolator as ink.anim.TransparencyInterpolator).SetStartTransparency(Start);
    }

    public void SetEndValue(float end)
    {
        End = end;
        (this.InternalInterpolator as ink.anim.TransparencyInterpolator).SetEndTransparency(End);
    }

    private void Create()
    {
        var TempInterpolator = new ink.anim.TransparencyInterpolator();
        TempInterpolator.SetStartTransparency(Start);
        TempInterpolator.SetEndTransparency(End);
        TempInterpolator.SetDuration(this.Duration);
        TempInterpolator.SetStartDelay(this.StartDelay);
        TempInterpolator.SetType(this.Type);
        TempInterpolator.SetMode(this.Mode);
        TempInterpolator.SetDirection(this.Direction);
        TempInterpolator.SetUseRelativeDuration(this.RelativeDuration);
        TempInterpolator.SetIsAdditive(this.IsAdditive);
        this.InternalInterpolator = TempInterpolator;
    }
}
