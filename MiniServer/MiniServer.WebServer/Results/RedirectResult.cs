using MiniServer.HTTP.Enums;
using MiniServer.HTTP.Headers;
using MiniServer.HTTP.Responses;

namespace MiniServer.WebServer.Results
{
    // Пренасочване: статус 303 See Other + header "Location".
    // Браузърът автоматично отива на новия адрес.
    public class RedirectResult : HttpResponse
    {
        public RedirectResult(string location)
            : base(HttpResponseStatusCode.SeeOther)
        {
            this.AddHeader(new HttpHeader("Location", location));
            this.AddHeader(new HttpHeader("Content-Length", "0"));
        }
    }
}
