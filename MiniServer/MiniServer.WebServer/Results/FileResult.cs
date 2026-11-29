using MiniServer.HTTP.Enums;
using MiniServer.HTTP.Headers;
using MiniServer.HTTP.Responses;

namespace MiniServer.WebServer.Results
{
    // Отговор със съдържанието на файл (HTML, CSS, JS, картинка...).
    // Работим с байтове, за да можем да пращаме и бинарни файлове.
    public class FileResult : HttpResponse
    {
        public FileResult(byte[] fileContent, string contentType)
            : base(HttpResponseStatusCode.Ok)
        {
            this.Content = fileContent;
            this.AddHeader(new HttpHeader("Content-Type", contentType));
            this.AddHeader(new HttpHeader("Content-Length", this.Content.Length.ToString()));
        }
    }
}
