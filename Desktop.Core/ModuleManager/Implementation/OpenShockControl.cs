using System.Collections.Immutable;
using OpenShock.Desktop.Backend;
using OpenShock.Desktop.ModuleBase.Api;
using OpenShock.Desktop.ModuleBase.Models;
using OpenShock.Desktop.Services;
using OpenShock.Desktop.Utils;
using OpenShock.MinimalEvents;

namespace OpenShock.Desktop.ModuleManager.Implementation;

public class OpenShockControl : IOpenShockControl, IAsyncDisposable
{
    private readonly BackendHubManager _backendHubManager;
    private readonly LiveControlManager _liveControlManager;

    private readonly IDisposable _onShockerLogSubscription;
    private readonly IDisposable _onControlSentSubscription;
    
    public OpenShockControl(BackendHubManager backendHubManager, LiveControlManager liveControlManager)
    {
        _backendHubManager = backendHubManager;
        _liveControlManager = liveControlManager;
        
        _onShockerLogSubscription = _backendHubManager.OnShockerLog.Subscribe(args =>
        {
            var logEvent = args.LogEventArgs;
            var sender = logEvent.Sender;
            
            var baseArgs = new RemoteControlledShockerArgs()
            {
                Sender = new ControlLogSender
                {
                    Id = sender.Id,
                    Name = sender.Name,
                    Image = sender.Image,
                    AdditionalItems = sender.AdditionalItems.AsReadOnly(),
                    ConnectionId = sender.ConnectionId,
                    CustomName = sender.CustomName,
                },
                Logs = logEvent.Logs.Select(log => new ControlLog
                {
                    Duration = log.Duration,
                    Intensity = log.Intensity,
                    Shocker = new GenericIn
                    {
                        Id = log.Shocker.Id,
                        Name = log.Shocker.Name
                    },
                    Type = (ControlType)log.Type,
                    ExecutedAt = log.ExecutedAt
                }).ToImmutableArray()
            };

            return args.IsRemote ? _onRemoteControlledShocker.InvokeAsyncParallel(baseArgs) : _onLocalControlledShocker.InvokeAsyncParallel(baseArgs);
        });

        _onControlSentSubscription = _backendHubManager.OnControlSent.Subscribe(args =>
            _onLocalControlSent.InvokeAsyncParallel(new LocalControlArgs
            {
                Shocks = args.Shocks.Select(SdkDtoMappings.ToModuleBaseControl).ToImmutableArray(),
                CustomName = args.CustomName
            }));
    }
    
    public Task Control(IEnumerable<ShockerControl> shocks, string? customName = null)
    {
        return _backendHubManager.Control(shocks.Select(SdkDtoMappings.ToSdkControl), customName);
    }

    public Task ControlAll(ushort duration, byte intensity, ControlType type, bool exclusive = false,
        string? customName = null)
    {
        return _backendHubManager.ControlAll(duration, intensity, (SDK.CSharp.Models.ControlType)type, exclusive,
            customName);
    }

    public void LiveControl(IEnumerable<Guid> shockers, byte intensity, ControlType type)
    {
        _liveControlManager.ControlShockers(shockers, intensity, (SDK.CSharp.Models.ControlType)type);
    }

    public void ControlAllShockers(byte intensity, ControlType type)
    {
        _liveControlManager.ControlAllShockers(intensity, (SDK.CSharp.Models.ControlType)type);
    }

    public IAsyncMinimalEventObservable<RemoteControlledShockerArgs> OnRemoteControlledShocker =>
        _onRemoteControlledShocker;
    private readonly AsyncMinimalEvent<RemoteControlledShockerArgs> _onRemoteControlledShocker = new();
    
    public IAsyncMinimalEventObservable<RemoteControlledShockerArgs> OnLocalControlledShocker =>
        _onLocalControlledShocker;
    private readonly AsyncMinimalEvent<RemoteControlledShockerArgs> _onLocalControlledShocker = new();

    public IAsyncMinimalEventObservable<LocalControlArgs> OnLocalControlSent => _onLocalControlSent;
    private readonly AsyncMinimalEvent<LocalControlArgs> _onLocalControlSent = new();

    private bool _disposed;
    
    public ValueTask DisposeAsync()
    {
        if (_disposed) return ValueTask.CompletedTask;
        _disposed = true;
        
        _onShockerLogSubscription.Dispose();
        _onControlSentSubscription.Dispose();
        GC.SuppressFinalize(this);
        return ValueTask.CompletedTask;
    }
    
    ~OpenShockControl()
    {
        DisposeAsync().AsTask().Wait();
    }
}