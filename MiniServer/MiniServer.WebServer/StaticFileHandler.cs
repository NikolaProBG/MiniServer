using MiniServer.HTTP.Requests;
using MiniServer.HTTP.Responses;
using MiniServer.WebServer.Results;

namespace MiniServer.WebServer
{
    // Отговаря за сервирането на статични файлове от папката wwwroot.
    // Пример: GET /about.html  ->  wwwroot/about.html
    //         GET /            ->  wwwroot/index.html
    public class StaticFileHandler
    {
        // Кой тип файл какъв Content-Type има (иначе браузърът не знае как да го покаже).
        private static readonly Dictionary<string, string> ContentTypes =
            new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { ".html", "text/html; charset=utf-8" },
                { ".htm",  "text/html; charset=utf-8" },
                { ".css",  "text/css; charset=utf-8" },
                { ".js",   "application/javascript; charset=utf-8" },
                { ".txt",  "text/plain; charset=utf-8" },
                { ".png",  "image/png" },
                { ".jpg",  "image/jpeg" },
                { ".jpeg", "image/jpeg" },
                { ".gif",  "image/gif" },
                { ".svg",  "image/svg+xml" },
                { ".ico",  "image/x-icon" },
            };

        private readonly string rootFolder;

        public StaticFileHandler(string rootFolder)
        {
            // Пълен път до wwwroot, напр. C:\...\bin\Debug\net10.0\wwwroot
            this.rootFolder = Path.GetFullPath(rootFolder);
        }

        // Връща FileResult, ако файлът съществува, иначе null.
        public IHttpResponse TryGetFile(IHttpRequest request)
        {
            string requestPath = request.Path;

            // "/" или "/папка/" -> търсим index.html в нея.
            if (requestPath.EndsWith("/"))
            {
                requestPath += "index.html";
            }

            // Махаме началната "/" и правим пълния път на диска.
            string relativePath = Uri.UnescapeDataString(requestPath.TrimStart('/'));
            string fullPath = Path.GetFullPath(Path.Combine(this.rootFolder, relativePath));

            // СИГУРНОСТ: не позволяваме "/../../Windows/..." - файлът трябва да е в wwwroot.
            if (!fullPath.StartsWith(this.rootFolder, StringComparison.OrdinalIgnoreCase))
            {
                return null;
            }

            if (!File.Exists(fullPath))
            {
                return null;
            }

            string extension = Path.GetExtension(fullPath);
            string contentType = ContentTypes.TryGetValue(extension, out string type)
                ? type
                : "application/octet-stream"; // непознат тип -> "просто байтове"

            byte[] content = File.ReadAllBytes(fullPath);
            return new FileResult(content, contentType);
        }
    }
}
