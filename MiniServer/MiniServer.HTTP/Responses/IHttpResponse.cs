using MiniServer.HTTP.Enums;
using MiniServer.HTTP.Headers;

namespace MiniServer.HTTP.Responses
{
    // Описва отговора, който сървърът връща на браузъра.
    public interface IHttpResponse
    {
        HttpResponseStatusCode StatusCode { get; set; }

        IHttpHeaderCollection Headers { get; }

        // Съдържанието (body) като байтове - може да е HTML, CSS, картинка...
        byte[] Content { get; set; }

        void AddHeader(HttpHeader header);

        // Целият отговор (статус ред + headers + body) като байтове.
        byte[] GetBytes();
    }
}
