namespace ink.Interpolation;

public class Effect : Interpolations
{

    private float Start;
    private float End;
    private ink.EffectType EffectType;
    private CName EffectName;
    private CName ParamName;
    
    public Effect(float start,
        float end,
        ink.EffectType effectType,
        CName effectName,
        CName paramName,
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
        EffectType = effectType;
        EffectName = effectName;
        ParamName = paramName;
        this.Duration = duration;
        this.StartDelay = startDelay;
        this.Type = type;
        this.Mode = mode;
        this.Direction = direction;
        this.RelativeDuration = useRelativeDuration;
        this.IsAdditive = isAdditive;
        Create();
    }

    public void SetParamName(CName paramName)
    {
        (this.InternalInterpolator as ink.anim.EffectInterpolator).SetParamName(paramName);
    }

    public void SetStartValue(float start)
    {
        Start = start;
        (this.InternalInterpolator as ink.anim.EffectInterpolator).SetStartValue(Start);
    }

    public void SetEndValue(float end)
    {
        End = end;
        (this.InternalInterpolator as ink.anim.EffectInterpolator).SetEndValue(End);
    }

    private void Create()
    {
        var TempInterpolator = new ink.anim.EffectInterpolator();
        TempInterpolator.SetStartValue(Start);
        TempInterpolator.SetEndValue(End);
        TempInterpolator.SetEffectType(EffectType);
        TempInterpolator.SetEffectName(EffectName);
        TempInterpolator.SetParamName(ParamName);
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
