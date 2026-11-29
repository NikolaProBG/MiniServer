using System.Text;
using MiniServer.HTTP.Enums;
using MiniServer.HTTP.Headers;
using MiniServer.HTTP.Responses;

namespace MiniServer.WebServer.Results
{
    // Готов отговор с HTML съдържание.
    // Content-Type казва на браузъра, че това е HTML (и в UTF-8 за кирилица),
    // а Content-Length - колко байта е съдържанието.
    public class HtmlResult : HttpResponse
    {
        public HtmlResult(string content, HttpResponseStatusCode statusCode = HttpResponseStatusCode.Ok)
            : base(statusCode)
        {
            this.Content = Encoding.UTF8.GetBytes(content);
            this.AddHeader(new HttpHeader("Content-Type", "text/html; charset=utf-8"));
            this.AddHeader(new HttpHeader("Content-Length", this.Content.Length.ToString()));
        }
    }
}
