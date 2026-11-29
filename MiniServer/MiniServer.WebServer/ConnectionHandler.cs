using System.Net.Sockets;
using System.Text;
using MiniServer.HTTP.Common;
using MiniServer.HTTP.Enums;
using MiniServer.HTTP.Exceptions;
using MiniServer.HTTP.Requests;
using MiniServer.HTTP.Responses;
using MiniServer.WebServer.Results;
using MiniServer.WebServer.Routing;

namespace MiniServer.WebServer
{
    // Обработва ЕДНА връзка с един клиент (браузър):
    //   1) чете текста на заявката от сокета
    //   2) прави от него HttpRequest
    //   3) намира кой да отговори (маршрут или статичен файл)
    //   4) изпраща байтовете на отговора и затваря връзката
    public class ConnectionHandler
    {
        private readonly Socket client;
        private readonly IServerRoutingTable serverRoutingTable;
        private readonly StaticFileHandler staticFileHandler;

        public ConnectionHandler(Socket client, IServerRoutingTable serverRoutingTable, StaticFileHandler staticFileHandler)
        {
            CoreValidator.ThrowIfNull(client, nameof(client));
            CoreValidator.ThrowIfNull(serverRoutingTable, nameof(serverRoutingTable));
            CoreValidator.ThrowIfNull(staticFileHandler, nameof(staticFileHandler));

            this.client = client;
            this.serverRoutingTable = serverRoutingTable;
            this.staticFileHandler = staticFileHandler;
        }

        public async Task ProcessRequestAsync()
        {
            try
            {
                string requestString = await this.ReadRequestAsync();

                // Браузърите понякога отварят връзка и не пращат нищо - игнорираме я.
                if (string.IsNullOrEmpty(requestString))
                {
                    return;
                }

                IHttpRequest request = new HttpRequest(requestString);
                Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {request.RequestMethod.ToString().ToUpper()} {request.Url}");

                IHttpResponse response = this.HandleRequest(request);
                await this.PrepareResponseAsync(response);
            }
            catch (BadRequestException e)
            {
                // Грешна заявка -> 400
                await this.PrepareResponseAsync(new TextResult(e.Message, HttpResponseStatusCode.BadRequest));
            }
            catch (Exception e)
            {
                // Всяка друга грешка -> 500 (сървърът НЕ спира да работи)
                await this.PrepareResponseAsync(new TextResult(e.Message, HttpResponseStatusCode.InternalServerError));
            }
            finally
            {
                this.client.Shutdown(SocketShutdown.Both);
                this.client.Close();
            }
        }

        // Чете байтовете от сокета, докато не получим всички headers (до "\r\n\r\n")
        // и, ако има Content-Length, докато не получим и цялото тяло.
        private async Task<string> ReadRequestAsync()
        {
            byte[] buffer = new byte[1024];
            List<byte> data = new List<byte>();
            int headersEnd = -1;
            int contentLength = 0;

            while (true)
            {
                int bytesRead = await this.client.ReceiveAsync(buffer, SocketFlags.None);

                // 0 байта = клиентът е затворил връзката.
                if (bytesRead == 0)
                {
                    break;
                }

                data.AddRange(buffer.Take(bytesRead));

                if (headersEnd < 0)
                {
                    string soFar = Encoding.UTF8.GetString(data.ToArray());
                    headersEnd = soFar.IndexOf("\r\n\r\n", StringComparison.Ordinal);

                    if (headersEnd >= 0)
                    {
                        contentLength = GetContentLength(soFar.Substring(0, headersEnd));
                        // headersEnd става брой байтове до началото на тялото.
                        headersEnd = Encoding.UTF8.GetByteCount(soFar.Substring(0, headersEnd)) + 4;
                    }
                }

                // Получили сме headers + цялото тяло -> спираме да четем.
                if (headersEnd >= 0 && data.Count >= headersEnd + contentLength)
                {
                    break;
                }
            }

            return Encoding.UTF8.GetString(data.ToArray());
        }

        // Намира стойността на Content-Length (колко байта е тялото на POST заявката).
        private static int GetContentLength(string headersText)
        {
            foreach (string line in headersText.Split(GlobalConstants.HttpNewLine))
            {
                if (line.StartsWith("Content-Length:", StringComparison.OrdinalIgnoreCase)
                    && int.TryParse(line.Substring("Content-Length:".Length).Trim(), out int length))
                {
                    return length;
                }
            }

            return 0;
        }

        // Първо търсим маршрут в таблицата, после статичен файл, накрая - 404.
        private IHttpResponse HandleRequest(IHttpRequest request)
        {
            if (this.serverRoutingTable.Contains(request.RequestMethod, request.Path))
            {
                return this.serverRoutingTable.Get(request.RequestMethod, request.Path).Invoke(request);
            }

            if (request.RequestMethod == HttpRequestMethod.Get)
            {
                IHttpResponse fileResponse = this.staticFileHandler.TryGetFile(request);
                if (fileResponse != null)
                {
                    return fileResponse;
                }
            }

            return new HtmlResult(
                $"<h1>404 - Страницата не е намерена</h1><p>Път: {System.Net.WebUtility.HtmlEncode(request.Path)}</p><a href=\"/\">Начало</a>",
                HttpResponseStatusCode.NotFound);
        }

        // Превръща отговора в байтове и ги изпраща на клиента.
        private async Task PrepareResponseAsync(IHttpResponse response)
        {
            byte[] byteSegments = response.GetBytes();
            await this.client.SendAsync(byteSegments, SocketFlags.None);
        }
    }
}
