using MiniServer.HTTP.Common;

namespace MiniServer.HTTP.Headers
{
    // Съхранява всички headers на заявка или отговор в Dictionary,
    // за да можем бързо (O(1)) да намерим header по неговото име.
    public class HttpHeaderCollection : IHttpHeaderCollection
    {
        private readonly Dictionary<string, HttpHeader> headers;

        public HttpHeaderCollection()
        {
            this.headers = new Dictionary<string, HttpHeader>();
        }

        // Добавя header. Ключ в речника е името на header-а.
        // Ако вече има header със същото име, новият го заменя.
        public void AddHeader(HttpHeader header)
        {
            CoreValidator.ThrowIfNull(header, nameof(header));
            this.headers[header.Key] = header;
        }

        // Проверява дали има header с такова име.
        public bool ContainsHeader(string key)
        {
            CoreValidator.ThrowIfNullOrEmpty(key, nameof(key));
            return this.headers.ContainsKey(key);
        }

        // Връща header-а или null, ако не съществува.
        public HttpHeader GetHeader(string key)
        {
            CoreValidator.ThrowIfNullOrEmpty(key, nameof(key));
            return this.headers.TryGetValue(key, out HttpHeader header) ? header : null;
        }

        // Всички headers, всеки на нов ред (разделени с \r\n).
        public override string ToString()
        {
            return string.Join(GlobalConstants.HttpNewLine, this.headers.Values);
        }
    }
}
