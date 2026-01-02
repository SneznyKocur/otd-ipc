using System.Net;
using System.Net.Sockets;
using System.Text;

namespace otd_ipc;

public class IpcSocket
{
    private Socket? listener;


    void init()
    {
        var hostName = Dns.GetHostName();
        IPHostEntry localhost = Task.Run(() => Dns.GetHostEntryAsync(hostName)).Result;
        // This is the IP address of the local machine
        IPAddress localIpAddress = localhost.AddressList[0];
        IPEndPoint ipEndPoint = new(localIpAddress, 11_000);
        Socket listener = new(
            ipEndPoint.AddressFamily,
            SocketType.Stream,
            ProtocolType.Tcp);
        listener.Bind(ipEndPoint);
        listener.Listen(6620);
        this.listener = listener.Accept();
    }
    public bool Initialize()
    {
        Thread thread = new(new ThreadStart(init));
        thread.Start();

        
        return true;
    }

    public bool IsConnected()
    {
        return listener != null && listener.Connected;
    }
    public bool IsInitialized()
    {
        return listener != null;
    }
    public void SendData(string data)
    {
        if (listener == null) return;

        byte[] byteData = Encoding.ASCII.GetBytes(data);

        // Send the data through the socket.
        listener.Send(byteData);
    }

    public void Dispose()
    {
        // Close the socket when done
        listener?.Shutdown(SocketShutdown.Both);
        listener?.Close();
    }
}