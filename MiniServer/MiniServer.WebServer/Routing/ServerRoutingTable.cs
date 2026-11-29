using MiniServer.HTTP.Common;
using MiniServer.HTTP.Enums;
using MiniServer.HTTP.Requests;
using MiniServer.HTTP.Responses;

namespace MiniServer.WebServer.Routing
{
    // Речник от речници:
    //   Get  -> { "/hello" -> функция, "/time" -> функция }
    //   Post -> { "/contact" -> функция }
    // Func<IHttpRequest, IHttpResponse> = "метод, който приема заявка и връща отговор".
    public class ServerRoutingTable : IServerRoutingTable
    {
        private readonly Dictionary<HttpRequestMethod, Dictionary<string, Func<IHttpRequest, IHttpResponse>>> routes;

        public ServerRoutingTable()
        {
            this.routes = new Dictionary<HttpRequestMethod, Dictionary<string, Func<IHttpRequest, IHttpResponse>>>();

            // Създаваме празен речник за всеки поддържан метод (Get, Post, Put, Delete).
            foreach (HttpRequestMethod method in Enum.GetValues<HttpRequestMethod>())
            {
                // StringComparer.OrdinalIgnoreCase -> "/Hello" и "/hello" са един и същ маршрут.
                this.routes[method] = new Dictionary<string, Func<IHttpRequest, IHttpResponse>>(StringComparer.OrdinalIgnoreCase);
            }
        }

        public void Add(HttpRequestMethod method, string path, Func<IHttpRequest, IHttpResponse> func)
        {
            CoreValidator.ThrowIfNullOrEmpty(path, nameof(path));
            CoreValidator.ThrowIfNull(func, nameof(func));

            this.routes[method][path] = func;
        }

        public bool Contains(HttpRequestMethod method, string path)
        {
            CoreValidator.ThrowIfNullOrEmpty(path, nameof(path));
            return this.routes[method].ContainsKey(path);
        }

        public Func<IHttpRequest, IHttpResponse> Get(HttpRequestMethod method, string path)
        {
            CoreValidator.ThrowIfNullOrEmpty(path, nameof(path));
            return this.routes[method][path];
        }
    }
}
