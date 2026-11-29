using System.Text;
using MiniServer.HTTP.Common;
using MiniServer.HTTP.Enums;
using MiniServer.HTTP.Headers;

namespace MiniServer.HTTP.Responses
{
    // Отговорът изглежда така:
    //   HTTP/1.1 200 Ok\r\n
    //   Content-Type: text/html\r\n
    //   Content-Length: 120\r\n
    //   \r\n
    //   <h1>Hello</h1>        <- съдържание (Content)
    public class HttpResponse : IHttpResponse
    {
        public HttpResponse()
        {
            this.Headers = new HttpHeaderCollection();
            this.Content = new byte[0];
        }

        // ": this()" първо извиква празния конструктор отгоре.
        public HttpResponse(HttpResponseStatusCode statusCode)
            : this()
        {
            CoreValidator.ThrowIfNull(statusCode, nameof(statusCode));
            this.StatusCode = statusCode;
        }

        public HttpResponseStatusCode StatusCode { get; set; }

        public IHttpHeaderCollection Headers { get; }

        public byte[] Content { get; set; }

        public void AddHeader(HttpHeader header)
        {
            CoreValidator.ThrowIfNull(header, nameof(header));
            this.Headers.AddHeader(header);
        }

        // Байтовете на текстовата част + байтовете на съдържанието.
        public byte[] GetBytes()
        {
            byte[] headerBytes = Encoding.UTF8.GetBytes(this.ToString());

            byte[] result = new byte[headerBytes.Length + this.Content.Length];
            Buffer.BlockCopy(headerBytes, 0, result, 0, headerBytes.Length);
            Buffer.BlockCopy(this.Content, 0, result, headerBytes.Length, this.Content.Length);

            return result;
        }

        // Статус ред + headers + празен ред (без съдържанието).
        public override string ToString()
        {
            StringBuilder result = new StringBuilder();

            result
                .Append($"{GlobalConstants.HttpOneProtocolFragment} {(int)this.StatusCode} {this.StatusCode}")
                .Append(GlobalConstants.HttpNewLine)
                .Append(this.Headers)
                .Append(GlobalConstants.HttpNewLine);

            // Празен ред - разделя headers от съдържанието.
            result.Append(GlobalConstants.HttpNewLine);

            return result.ToString();
        }
    }
}
