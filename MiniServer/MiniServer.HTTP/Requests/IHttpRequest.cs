using MiniServer.HTTP.Enums;
using MiniServer.HTTP.Headers;

namespace MiniServer.HTTP.Requests
{
    // Описва данните, които имаме за една HTTP заявка.
    public interface IHttpRequest
    {
        // Само пътят, напр. "/home/index".
        string Path { get; }

        // Целият URL, напр. "/home/index?search=nissan#hashtag".
        string Url { get; }

        // Параметрите от тялото на POST заявка (username=pesho&password=123).
        Dictionary<string, object> FormData { get; }

        // Параметрите от query string-а (?search=nissan&category=SUV).
        Dictionary<string, object> QueryData { get; }

        IHttpHeaderCollection Headers { get; }

        HttpRequestMethod RequestMethod { get; }
    }
}
