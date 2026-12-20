namespace ink.Interpolation;

public class Rotation : Interpolations
{

    private float Start;
    private float End;
    private bool ShortPath;

    public Rotation(float start,
        float end,
        bool shortPath = false,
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
        ShortPath = shortPath;
        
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
        (this.InternalInterpolator as ink.anim.RotationInterpolator).SetStartRotation(Start);
    }

    public void SetEndValue(float end)
    {
        End = end;
        (this.InternalInterpolator as ink.anim.RotationInterpolator).SetEndRotation(End);
    }

    public void SetShortPath(bool shortPath)
    {
        ShortPath = shortPath;
        (this.InternalInterpolator as ink.anim.RotationInterpolator).SetGoShortPath(ShortPath);
    }

    private void Create()
    {
        var TempInterpolator = new ink.anim.RotationInterpolator();
        TempInterpolator.SetStartRotation(Start);
        TempInterpolator.SetEndRotation(End);
        TempInterpolator.SetGoShortPath(ShortPath);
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
