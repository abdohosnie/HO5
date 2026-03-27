using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class EchoServer
{
    static void Main()
    {
        IPEndPoint ipEnd = new IPEndPoint(IPAddress.Any, 9090);

        Socket serverSocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

        serverSocket.Bind(ipEnd);
        serverSocket.Listen(10);

        Console.WriteLine("Server is running on port 9090...");

        while (true)
        {
            Socket clientSocket = serverSocket.Accept();
            Console.WriteLine("Client connected!");

            Thread clientThread = new Thread(() => HandleClient(clientSocket));
            clientThread.Start();
        }
    }

    static void HandleClient(Socket clientSocket)
    {
        string message = "";

        try
        {
            while (true)
            {
                byte[] buffer = new byte[1024];
                int received = clientSocket.Receive(buffer);

                if (received == 0) break;

                message = Encoding.UTF8.GetString(buffer, 0, received);
                Console.WriteLine("Client: " + message);

                if (message.ToLower() == "bye")
                    break;

                string reply = "Message received: " + message;
                byte[] data = Encoding.UTF8.GetBytes(reply);

                clientSocket.Send(data);
            }
        }
        catch
        {
            Console.WriteLine("Client disconnected unexpectedly.");
        }

        clientSocket.Close();
        Console.WriteLine("Client connection closed.");
    }
}