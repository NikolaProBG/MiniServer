using MiniServer.HTTP.Common;

namespace MiniServer.HTTP.Headers
{
    // Един HTTP header: двойка ключ-стойност, например "Host: localhost:8000".
    public class HttpHeader
    {
        public HttpHeader(string key, string value)
        {
            // Не позволяваме празен ключ или празна стойност.
            CoreValidator.ThrowIfNullOrEmpty(key, nameof(key));
            CoreValidator.ThrowIfNullOrEmpty(value, nameof(value));

            this.Key = key;
            this.Value = value;
        }

        // Името на header-а (напр. "Content-Type").
        public string Key { get; }

        // Стойността (напр. "text/html").
        public string Value { get; }

        // Връща header-а във формата, в който се праща по мрежата.
        public override string ToString()
        {
            return $"{this.Key}: {this.Value}";
        }
    }
}
