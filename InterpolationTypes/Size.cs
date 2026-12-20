namespace ink.Interpolation;

public class Size : Interpolations
{

    private Vector2 Start;
    private Vector2 End;

    public Size(Vector2 start,
        Vector2 end,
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

    public void SetStartValue(Vector2 start)
    {
        Start = start;
        (this.InternalInterpolator as ink.anim.SizeInterpolator).SetStartSize(Start);
    }

    public void SetEndValue(Vector2 end)
    {
        End = end;
        (this.InternalInterpolator as ink.anim.SizeInterpolator).SetEndSize(End);
    }

    private void Create()
    {
        var TempInterpolator = new ink.anim.SizeInterpolator();
        TempInterpolator.SetStartSize(Start);
        TempInterpolator.SetEndSize(End);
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
