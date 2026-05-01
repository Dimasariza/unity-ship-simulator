using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using UnityEngine;
public class ServerScript : MonoBehaviour
{
    public TcpListener server = null;
    public TcpClient client = new TcpClient();
    public NetworkStream stream = null;
    Thread thread;
    private float updateInterval = 0.1f; // Interval in seconds
    public string networkAddress;
    public int portAddress;
    public string messageToClient;

    public ServerScript(string networkAddress = "", int portAddress = 1000)
    {
        this.portAddress = portAddress;
        this.networkAddress = networkAddress;
        this.thread = new Thread(new ThreadStart(SetupServer));
        this.thread.Start();
    }

    private void SetupServer()
    {
        try
        {
            IPAddress localAddr = IPAddress.Parse(networkAddress);
            server = new TcpListener(localAddr, portAddress);
            server.Start();

            byte[] buffer = new byte[1024];
            string data = null;

            while (true)
            {
                Debug.Log("Waiting for connection...");
                client = server.AcceptTcpClient();

                data = null;
                stream = client.GetStream();

                int i;

                while ((i = stream.Read(buffer, 0, buffer.Length)) != 0)
                {
                    data = Encoding.UTF8.GetString(buffer, 0, i);
                    Debug.Log("Received: " + data);

                    string response = "Server response: " + data.ToString();
                    SendMessageToClient(message: response);
                }
                client.Close();
            }
        }
        catch (SocketException e)
        {
            Debug.Log("SocketException: " + e);
        }
        finally
        {
            server.Stop();
        }
    }

    private void OnApplicationQuit()
    {
        stream.Close();
        client.Close();
        server.Stop();
        thread.Abort();
    }

    public void SendMessageToClient(string message)
    {
        byte[] msg = Encoding.UTF8.GetBytes(message);
        messageToClient = message;
        stream.Write(msg, 0, msg.Length);
    }
}
