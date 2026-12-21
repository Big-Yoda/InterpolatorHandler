static class InterpolatorExamples
{
    public static void UsingHandlersInterpolators()
    {
        var Widget = new ink.Widget();

        
        // Play Interpolations with Handler but without handling callbacks
        var ScaleAnim = new ink.Interpolation.Scale(new Vector2(.2f, .1f), new Vector2(1f,1f),
            duration: .5f,
            startDelay: 0f,
            type: ink.anim.InterpolationType.Linear,
            mode: ink.anim.InterpolationMode.EasyInOut,
            direction: ink.anim.InterpolationDirection.FromTo,
            useRelativeDuration: false,
            isAdditive: false
            );
        var TransAnim = new ink.Interpolation.Transparency(0.5f, 1f, duration: .5f);
        var WidgetPlayer = new ink.Interpolation.Player(Widget);
        WidgetPlayer.Play(ScaleAnim, TransAnim);


        // All interpolation types includes options to set all the regular paramater values & only requires the first 2 (with a few exceptions).
        // Optional options available for all types are (with their default values):
        //      duration: 1f
        //      startDelay: 0f
        //      type: ink.anim.InterpolationType.Linear
        //      mode: ink.anim.InterpolationMode.EasyInOut
        //      direction: ink.anim.InterpolationDirection.FromTo
        //      useRelativeDuration: false
        //      isAdditive: false
        // The first 2 parameters are the start & finish values. (Different Interpolators require different types)
        // In order to change the Start & End values after Interpolation has been created there are 2 setter functions.
        //  Example (They only require 1 parameter which corresponds to whatever type it needs):
        //      <Interpolation>.SetStartValue(new start value)
        //      <Interpolation>.SetEndValue(new end value)
        // Exceptions are (currently):
        // ink.Interpolation.Effect:
        // Requires 3 more, which are ink.EffectType, EffectName & EffectParameter.
        //  Example:
        //      var effect = ink.Interpolation.Effect(0.0f, 1.0f, ink.EffectType.ScanlineWipe, new CName("RadialWipe"), new CName("transition));
        //  Example For changing EffectParameter Value:
        //      TBA



        // <Player>.Play() supports up to 2 Interpolations as parameters
        //  Example (Playing 1 or 2 Interpolations at the same time.):
        //      <Player>.Play(ScaleAnim)
        //      <Player>.Play(ScaleAnim, TransAnim)
        // after that use either a ink.Interpolation.Interpolations array or List.
        //  Example (Playing 3 Interpolations at the same time.):
        //      <Player>.Play(new ink.Interpolation.Interpolations[] {ScaleAnim, TransAnim, RotationAnim});
        //      <Player>.Play(new List<ink.Interpolation.Interpolations>() {ScaleAnim, TransAnim, RotationAnim});
        // <Player>.Play() still return a singular Proxy for no matter how many interpolations are ran at the same time.
        // The callbacks will behave the same as Internal callbacks.

        // <Player>.SetAnimationOptions(Options, (Optional)Clear) Allows you to play animations with the built-in ink.anim.PlaybackOptions.
        // Setting the Clear parameter will clear the PlaybackOptions from the player after its first use, Defaults to false.
        //  Example (Looping an animation 3 times, Options taken from: https://docs.replay.re/features/ink/):
        //      <Player>.SetAnimationOptions(new ink.anim.PlaybackOptions() { loopType = ink.anim.LoopType.PingPong, loopCounter = 3 });
        // <Player>.ClearAnimationOptions() will clear all animation options for the player instance.

        // <Proxy>.On() requires 2 parameters, first one is the event type (ink.anim.EventType), the second is the callback itself.
        // The callback only pass 1 argument which is ink.Interpolation.ProxyEvent, this currently includes 2 parameters,
        // .proxy is the default ink.anim.Proxy handler.
        // .widgetRef is a ink.WidgetReference to the widget playing the interpolation. In order to get the actual Widget, see example
        //  Example (This will hide the Widget after the interpolation is finished):
        //      <Player>.Play(<Interpolation>).On(ink.anim.EventType.OnFinish, (ink.Interpolation.ProxyEvent proxy) =>
        //      {
        //          var Widget = proxy.widgetRef.widget.Upgrade();
        //          Widget.SetVisible(false);
        //      });



        // Play Interpolation with Handler & use a singular callback
        var ScaleAnim2 = new ink.Interpolation.Scale(new Vector2(.2f, .1f), new Vector2(1f, 1f), duration: .5f);
        var WidgetPlayer2 = new ink.Interpolation.Player(Widget);
        WidgetPlayer2.Play(ScaleAnim2).On(ink.anim.EventType.OnFinish, (ink.Interpolation.ProxyEvent proxy) =>
        {
            // Executes once when OnFinish is called.
            Console.WriteLine("Event Finished");
        });

        // Play Interpolation with Handler with multiple callbacks
        var TransAnim3 = new ink.Interpolation.Transparency(0f, 1f, duration: .5f, startDelay: 1f);
        var WidgetPlayer3 = new ink.Interpolation.Player(Widget);
        var Proxy3 = WidgetPlayer3.Play(TransAnim3);
        Proxy3.On(ink.anim.EventType.OnStart, (ink.Interpolation.ProxyEvent proxy) =>
        {
            // Executes once when OnStart is called.
            Console.WriteLine("Event Started");
        });
        Proxy3.On(ink.anim.EventType.OnFinish, (ink.Interpolation.ProxyEvent proxy) =>
        {
            // Executes once when OnFinish is called.
            Console.WriteLine("Event Finished");
        });

    }

    public static void UsingInternalInterpolators()
    {
        var Widget = new ink.Widget();


        // Play Interpolation with Internal Handler but with custom callbacks
        var ScaleAnim = new ink.anim.ScaleInterpolator();
        ScaleAnim.SetStartScale(new Vector2(.2f, .1f));
        ScaleAnim.SetEndScale(new Vector2(1f, 1f));
        ScaleAnim.SetDuration(.5f);

        var ScaleDef = new ink.anim.Definition();
        ScaleDef.AddInterpolator(ScaleAnim);

        var Proxy = new ink.Interpolation.Proxy();
        Proxy.Bind(Widget.PlayAnimation(ScaleDef));
        Proxy.On(ink.anim.EventType.OnFinish, (ink.Interpolation.ProxyEvent proxy) =>
        {
            // Executes once when OnFinish is called.
            Console.WriteLine("Event Finished");
        });

        // Play Interpolation with Internal Handler & a singular callback
        var ScaleAnim2 = new ink.anim.ScaleInterpolator();
        ScaleAnim2.SetStartScale(new Vector2(.2f, .1f));
        ScaleAnim2.SetEndScale(new Vector2(1f, 1f));
        ScaleAnim2.SetDuration(.5f);
        var ScaleDef2 = new ink.anim.Definition();
        ScaleDef2.AddInterpolator(ScaleAnim2);
        var Proxy2 = Widget.PlayAnimation(ScaleDef2);
        var FinishFunction2 = re.ScriptCallbacks.Create((ink.anim.Proxy _) =>
        {
            // Executes once when OnFinish (Which we specify further down) is called.
            Console.WriteLine("Event Finished");
        }, owner: Widget, once: true);
        Proxy2.RegisterToCallback(ink.anim.EventType.OnFinish, FinishFunction2.Instance, FinishFunction2.Function);


        // Play Interpolation with Internal Handler & Multiple callbacks
        var ScaleAnim3 = new ink.anim.ScaleInterpolator();
        ScaleAnim3.SetStartScale(new Vector2(.2f, .1f));
        ScaleAnim3.SetEndScale(new Vector2(1f, 1f));
        ScaleAnim3.SetDuration(.5f);
        var ScaleDef3 = new ink.anim.Definition();
        ScaleDef3.AddInterpolator(ScaleAnim3);
        var Proxy3 = Widget.PlayAnimation(ScaleDef3);
        var StartFunction3 = re.ScriptCallbacks.Create((ink.anim.Proxy _) =>
        {
            // Executes once when OnStart (Which we specify further down) is called.
            Console.WriteLine("Event Started");
        }, owner: Widget, once: true);
        var FinishFunction3 = re.ScriptCallbacks.Create((ink.anim.Proxy _) =>
        {
            // Executes once when OnFinish (Which we specify further down) is called.
            Console.WriteLine("Event Finished");
        }, owner: Widget, once: true);
        Proxy3.RegisterToCallback(ink.anim.EventType.OnStart, StartFunction3.Instance, StartFunction3.Function);
        Proxy3.RegisterToCallback(ink.anim.EventType.OnFinish, FinishFunction3.Instance, FinishFunction3.Function);

    }


}
