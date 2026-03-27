using System;
using System.Net;
using System.Net.Sockets;
using System.Text;

class Client
{
    static void Main()
    {
        IPEndPoint serverEndPoint = new IPEndPoint(IPAddress.Parse("127.0.0.1"), 9090);

        Socket clientSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

        clientSocket.Connect(serverEndPoint);

        while (true)
        {
            Console.Write("You: ");
            string message = Console.ReadLine();

            byte[] data = Encoding.UTF8.GetBytes(message);
            clientSocket.Send(data);

            if (message.ToLower() == "bye")
                break;

            byte[] buffer = new byte[1024];
            int received = clientSocket.Receive(buffer);

            string reply = Encoding.UTF8.GetString(buffer, 0, received);
            Console.WriteLine("Server: " + reply);
        }

        clientSocket.Close();
    }
}