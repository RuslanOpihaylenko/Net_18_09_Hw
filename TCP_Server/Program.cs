using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

namespace TCP_Client;
class Program
{
    static void Main()
    {
        TcpListener listener = new TcpListener(IPAddress.Any, 10700);
        listener.Start();
        Console.WriteLine("Server On.Weiting conection...");

        while (true)
        {
            TcpClient client = listener.AcceptTcpClient();
            IPEndPoint remoteEndPoint = client.Client.RemoteEndPoint as IPEndPoint;
            NetworkStream stream = client.GetStream();

            byte[] buffer = new byte[1024];
            int bytesRead = stream.Read(buffer, 0, buffer.Length);
            string request = Encoding.UTF8.GetString(buffer, 0, bytesRead).Trim();

            Console.WriteLine($"Ask from client: {request}");

            string response = "";
            if (request.ToLower() == "time")
                response = DateTime.Now.ToString("HH:mm:ss");
            else if (request.ToLower() == "date")
                response = DateTime.Now.ToString("dd.MM.yyyy");
            else
                response = "Error";

            byte[] responseBytes = Encoding.UTF8.GetBytes(response);
            stream.Write(responseBytes, 0, responseBytes.Length);

            Console.WriteLine($"О {DateTime.Now:HH:mm} from {remoteEndPoint.Address} get line: {response}");

            stream.Close();
            client.Close();
        }
    }
}
