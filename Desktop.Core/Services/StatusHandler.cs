using OpenShock.MinimalEvents;
using OpenShock.SDK.CSharp.Hub;

namespace OpenShock.Desktop.Services;

public sealed class StatusHandler
{
    
    public IAsyncMinimalEventObservable OnWebsocketStatusChanged => _onWebsocketStatusChanged;
    private readonly AsyncMinimalEvent _onWebsocketStatusChanged = new();
    private readonly ILogger<StatusHandler> _logger;

    public StatusHandler(OpenShockHubClient hubClient, LiveControlManager liveControlManager, ILogger<StatusHandler> logger)
    {
        _logger = logger;
        
        hubClient.OnReconnecting.Subscribe(_ => _onWebsocketStatusChanged.InvokeAsyncParallel());
        hubClient.OnReconnected.Subscribe(_ => _onWebsocketStatusChanged.InvokeAsyncParallel());
        hubClient.OnClosed.Subscribe(_ => _onWebsocketStatusChanged.InvokeAsyncParallel());
        hubClient.OnConnected.Subscribe(_ => _onWebsocketStatusChanged.InvokeAsyncParallel());
        liveControlManager.OnStateUpdated.Subscribe(() => _onWebsocketStatusChanged.InvokeAsyncParallel());
    }
}