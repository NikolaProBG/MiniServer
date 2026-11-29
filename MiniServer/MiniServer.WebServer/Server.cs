using System.Net;
using System.Net.Sockets;
using MiniServer.HTTP.Common;
using MiniServer.WebServer.Routing;

namespace MiniServer.WebServer
{
    // Самият сървър: "слуша" на даден порт и приема TCP връзки.
    // За всяка нова връзка пуска отделен ConnectionHandler.
    public class Server
    {
        private const string LocalhostIpAddress = "127.0.0.1";

        private readonly int port;
        private readonly TcpListener listener;
        private readonly IServerRoutingTable serverRoutingTable;
        private readonly StaticFileHandler staticFileHandler;
        private bool isRunning;

        public Server(int port, IServerRoutingTable serverRoutingTable, string staticFilesFolder)
        {
            CoreValidator.ThrowIfNull(serverRoutingTable, nameof(serverRoutingTable));

            this.port = port;
            this.serverRoutingTable = serverRoutingTable;
            this.staticFileHandler = new StaticFileHandler(staticFilesFolder);

            // TcpListener отваря сокет на 127.0.0.1:port.
            this.listener = new TcpListener(IPAddress.Parse(LocalhostIpAddress), port);
        }

        public async Task RunAsync()
        {
            this.listener.Start();
            this.isRunning = true;

            Console.WriteLine($"Сървърът работи на http://localhost:{this.port}/");
            Console.WriteLine("Натиснете Ctrl+C за спиране.");

            while (this.isRunning)
            {
                // Чакаме (без да блокираме нишката) следващия клиент.
                Socket client = await this.listener.AcceptSocketAsync();

                // Обработваме го паралелно, за да можем веднага да приемем следващия.
                _ = Task.Run(() => this.Listen(client));
            }
        }

        private async Task Listen(Socket client)
        {
            ConnectionHandler connectionHandler = new ConnectionHandler(client, this.serverRoutingTable, this.staticFileHandler);
            await connectionHandler.ProcessRequestAsync();
        }
    }
}
