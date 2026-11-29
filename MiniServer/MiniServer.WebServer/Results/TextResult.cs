using System.Text;
using MiniServer.HTTP.Enums;
using MiniServer.HTTP.Headers;
using MiniServer.HTTP.Responses;

namespace MiniServer.WebServer.Results
{
    // Готов отговор с обикновен текст (text/plain).
    // Използва се основно за съобщения за грешки.
    public class TextResult : HttpResponse
    {
        public TextResult(string content, HttpResponseStatusCode statusCode)
            : base(statusCode)
        {
            this.Content = Encoding.UTF8.GetBytes(content);
            this.AddHeader(new HttpHeader("Content-Type", "text/plain; charset=utf-8"));
            this.AddHeader(new HttpHeader("Content-Length", this.Content.Length.ToString()));
        }
    }
}
