using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace TCP_client;
class Program
{
    static void Main()
    {
        TcpClient client = new TcpClient("127.0.0.1", 5000);
        NetworkStream stream = client.GetStream();
        Console.Write("Enter (date/time): ");
        string ask = Console.ReadLine();
        byte[] data = Encoding.UTF8.GetBytes(ask);
        stream.Write(data, 0, data.Length);

        byte[] buffer = new byte[1024];
        int bytesRead = stream.Read(buffer, 0, buffer.Length);
        string response = Encoding.UTF8.GetString(buffer, 0, bytesRead);

        IPEndPoint remoteEndPoint = client.Client.RemoteEndPoint as IPEndPoint;
        Console.WriteLine($"О {DateTime.Now:HH:mm} from {remoteEndPoint.Address} get line: {response}");

        stream.Close();
        client.Close();
        Console.ReadKey();
    }
}
