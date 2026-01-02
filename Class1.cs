namespace otd_ipc;
using OpenTabletDriver.Plugin.Attributes;
using OpenTabletDriver.Plugin.Tablet;
using OpenTabletDriver.Plugin.Output;

[PluginName("IPC Output")]
public class Ipc : IPositionedPipelineElement<IDeviceReport>
{
    public PipelinePosition Position => PipelinePosition.PostTransform;

    public event Action<IDeviceReport>? Emit;

    private IpcSocket? socket;

    public void Consume(IDeviceReport report)
    {
        if (socket == null)
        {
            socket = new IpcSocket();
            socket.Initialize();
        }

        if (socket != null && socket.IsInitialized() && socket.IsConnected()) {
            if (report is IAbsolutePositionReport positionReport)
            {
              string data = $"{positionReport.Position.X}|{positionReport.Position.Y}\n";
              Task.Run(() => socket.SendData(data));
            }

        } else
        {
            Emit?.Invoke(report);
        }
    }
}
