using System.Net;
using MiniServer.HTTP.Common;
using MiniServer.HTTP.Enums;
using MiniServer.HTTP.Exceptions;
using MiniServer.HTTP.Extensions;
using MiniServer.HTTP.Headers;

namespace MiniServer.HTTP.Requests
{
    // Превръща "суровия" текст на заявката в обект със свойства.
    //
    // Пример за requestString:
    //   GET /home/index?search=nissan#hashtag HTTP/1.1\r\n
    //   Host: localhost:8000\r\n
    //   Accept: text/plain\r\n
    //   \r\n
    //   username=pesho&password=12345      <- тяло (само при POST)
    public class HttpRequest : IHttpRequest
    {
        public HttpRequest(string requestString)
        {
            CoreValidator.ThrowIfNullOrEmpty(requestString, nameof(requestString));

            this.FormData = new Dictionary<string, object>();
            this.QueryData = new Dictionary<string, object>();
            this.Headers = new HttpHeaderCollection();

            // Тук започва цялото парсване.
            this.ParseRequest(requestString);
        }

        public string Path { get; private set; }

        public string Url { get; private set; }

        public Dictionary<string, object> FormData { get; }

        public Dictionary<string, object> QueryData { get; }

        public IHttpHeaderCollection Headers { get; }

        public HttpRequestMethod RequestMethod { get; private set; }

        // Request line-ът трябва да има точно 3 части: метод, URL, протокол,
        // и протоколът трябва да е "HTTP/1.1".
        private bool IsValidRequestLine(string[] requestLine)
        {
            return requestLine.Length == 3
                && requestLine[2] == GlobalConstants.HttpOneProtocolFragment;
        }

        // Query string-ът е валиден, ако не е празен и има поне един параметър.
        private bool IsValidRequestQueryString(string queryString, string[] queryParameters)
        {
            return !string.IsNullOrEmpty(queryString)
                && queryParameters.Length >= 1;
        }

        // "GET" -> Capitalize() -> "Get" -> Enum.TryParse -> HttpRequestMethod.Get
        // Не използваме switch/if, а директно преобразуване от текст към enum.
        private void ParseRequestMethod(string[] requestLine)
        {
            bool parsed = Enum.TryParse(requestLine[0].Capitalize(), out HttpRequestMethod method);

            // TryParse приема и числа ("1"), затова проверяваме и IsDefined.
            if (!parsed || !Enum.IsDefined(method))
            {
                throw new BadRequestException();
            }

            this.RequestMethod = method;
        }

        // URL-ът е вторият елемент от request line-а.
        private void ParseRequestUrl(string[] requestLine)
        {
            this.Url = requestLine[1];
        }

        // Пътят е частта от URL-а преди '?' (query) и '#' (fragment).
        // "/home/index?search=nissan#hashtag" -> "/home/index"
        private void ParseRequestPath()
        {
            this.Path = this.Url.Split(new[] { '?', '#' }, StringSplitOptions.RemoveEmptyEntries)[0];
        }

        // Обхождаме редовете след request line-а до първия празен ред.
        // Всеки ред е "Ключ: Стойност" и става HttpHeader.
        private void ParseHeaders(string[] requestContent)
        {
            foreach (string line in requestContent)
            {
                // Празният ред бележи края на headers.
                if (string.IsNullOrEmpty(line))
                {
                    break;
                }

                // Делим само на първото ": ", защото стойността може да съдържа ":"
                // (напр. "Host: localhost:8000").
                string[] headerParts = line.Split(new[] { ": " }, 2, StringSplitOptions.None);

                if (headerParts.Length != 2)
                {
                    throw new BadRequestException();
                }

                this.Headers.AddHeader(new HttpHeader(headerParts[0], headerParts[1]));
            }

            // По стандарт HTTP/1.1 header-ът Host е задължителен.
            if (!this.Headers.ContainsHeader(GlobalConstants.HostHeaderKey))
            {
                throw new BadRequestException();
            }
        }

        // Бисквитките ще бъдат реализирани в следващо упражнение (Cookies папка).
        // Методът е оставен празен, за да съвпада структурата с учебния материал.
        private void ParseCookies()
        {
        }

        // Взимаме частта между '?' и '#' и я делим на параметри.
        // "?search=nissan&category=SUV" -> QueryData["search"]="nissan", QueryData["category"]="SUV"
        private void ParseQueryParameters()
        {
            // Ако няма '?', няма query string - нищо не правим.
            if (!this.Url.Contains('?'))
            {
                return;
            }

            string queryString = this.Url
                .Split('?', 2)[1]   // всичко след '?'
                .Split('#')[0];      // без fragment-а

            string[] queryParameters = queryString.Split('&', StringSplitOptions.RemoveEmptyEntries);

            if (!this.IsValidRequestQueryString(queryString, queryParameters))
            {
                throw new BadRequestException();
            }

            this.FillDictionary(queryParameters, this.QueryData);
        }

        // Тялото на POST заявката има същия формат като query string-а.
        private void ParseFormDataParameters(string formData)
        {
            // Ако няма тяло (напр. при GET) - нищо не правим.
            if (string.IsNullOrEmpty(formData))
            {
                return;
            }

            string[] formParameters = formData.Split('&', StringSplitOptions.RemoveEmptyEntries);

            this.FillDictionary(formParameters, this.FormData);
        }

        // Wrapping метод - просто извиква двата метода за параметри.
        private void ParseRequestParameters(string formData)
        {
            this.ParseQueryParameters();
            this.ParseFormDataParameters(formData);
        }

        // Помощен метод: "key=value" -> dictionary[key] = value.
        // WebUtility.UrlDecode превръща "%D0%98" в кирилица и "+" в интервал.
        private void FillDictionary(string[] parameters, Dictionary<string, object> dictionary)
        {
            foreach (string parameter in parameters)
            {
                string[] parts = parameter.Split('=', 2);

                string key = WebUtility.UrlDecode(parts[0]);
                string value = parts.Length > 1 ? WebUtility.UrlDecode(parts[1]) : string.Empty;

                if (string.IsNullOrEmpty(key))
                {
                    throw new BadRequestException();
                }

                dictionary[key] = value;
            }
        }

        // Главният метод - точно по схемата от упражнението.
        private void ParseRequest(string requestString)
        {
            // 1) Делим цялата заявка на редове по \r\n.
            string[] splitRequestContent = requestString
                .Split(new[] { GlobalConstants.HttpNewLine }, StringSplitOptions.None);

            // 2) Първият ред е request line-ът: "GET /url HTTP/1.1".
            string[] requestLine = splitRequestContent[0].Trim()
                .Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);

            // 3) Проверяваме дали е валиден.
            if (!this.IsValidRequestLine(requestLine))
            {
                throw new BadRequestException();
            }

            // 4) Попълваме метода, URL-а и пътя.
            this.ParseRequestMethod(requestLine);
            this.ParseRequestUrl(requestLine);
            this.ParseRequestPath();

            // 5) Headers - всички редове без първия.
            this.ParseHeaders(splitRequestContent.Skip(1).ToArray());
            this.ParseCookies();

            // 6) Последният ред е тялото (при GET е празен низ).
            this.ParseRequestParameters(splitRequestContent[splitRequestContent.Length - 1]);
        }
    }
}
