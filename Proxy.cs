namespace ink.Interpolation;

public struct ProxyEvent
{
    public ink.anim.Proxy proxy;
    public ink.WidgetReference widgetRef;
}
public class Proxy
{
    private ink.anim.Proxy ExternalProxy;
    public Proxy() {}
    
    public void Bind(ink.anim.Proxy extProxy)
    {
        ExternalProxy = extProxy;
    }
    
    public void On(ink.anim.EventType type, Action<ProxyEvent> func)
    {
        var FunctionItself = re.ScriptCallbacks.Create((ink.anim.Proxy _) =>
        {
            var ret = new ProxyEvent();
            ret.proxy = _;
            ret.widgetRef = new ink.WidgetReference() { widget = _.GetTargets().First() };
            func.Invoke(ret);
        }, owner: ExternalProxy, once: true);
        ExternalProxy.RegisterToCallback(type, FunctionItself.Instance, FunctionItself.Function);
    }
    
    public ink.anim.Proxy GetDefaultProxy()
    {
        return ExternalProxy;
    }

    public void Pause()
    {
        if (ExternalProxy.IsValid() && ExternalProxy.IsPlaying()) ExternalProxy.Pause();
    }

    public void Resume()
    {
        if (ExternalProxy.IsValid() && ExternalProxy.IsPaused()) ExternalProxy.Resume();
    }

    public void Stop()
    {
        if (ExternalProxy.IsValid() && ExternalProxy.IsValid()) ExternalProxy.Stop();
    }

    public void Restart()
    {
        if (ExternalProxy.IsValid())
        {
            ExternalProxy.GotoStartAndStop();
            Resume();
        }
    }

    public bool HasFailed()
    {
        return !ExternalProxy.IsLoading() && ExternalProxy.IsLoadingFailed();
    }
}
