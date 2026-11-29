namespace MiniServer.HTTP.Headers
{
    // Описва какво може да прави колекцията от headers ("repository").
    public interface IHttpHeaderCollection
    {
        void AddHeader(HttpHeader header);

        bool ContainsHeader(string key);

        HttpHeader GetHeader(string key);
    }
}
