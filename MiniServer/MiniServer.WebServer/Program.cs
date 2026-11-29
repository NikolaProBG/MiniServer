using System.Net;
using System.Text;
using MiniServer.HTTP.Enums;
using MiniServer.HTTP.Requests;
using MiniServer.WebServer;
using MiniServer.WebServer.Results;
using MiniServer.WebServer.Routing;

// За да се показва кирилицата правилно в конзолата.
Console.OutputEncoding = Encoding.UTF8;

// 1) Създаваме таблицата с маршрути.
IServerRoutingTable routes = new ServerRoutingTable();

// 2) Динамични страници (генерирани с C# код).
//    Статичните файлове (index.html, about.html...) НЕ се описват тук -
//    сървърът ги намира автоматично в папка wwwroot.

// GET /hello?name=Никола -> поздрав с параметър от query string-а
routes.Add(HttpRequestMethod.Get, "/hello", request =>
{
    string name = request.QueryData.ContainsKey("name")
        ? request.QueryData["name"].ToString()
        : "непознат";

    return new HtmlResult(Page("Здравей", $"<h1>Здравей, {WebUtility.HtmlEncode(name)}!</h1>"));
});

// GET /time -> текущото време на сървъра
routes.Add(HttpRequestMethod.Get, "/time", request =>
    new HtmlResult(Page("Време", $"<h1>Часът на сървъра е {DateTime.Now:HH:mm:ss}</h1>")));

// GET /request-info -> показва как сървърът е парснал заявката (полезно за учене)
routes.Add(HttpRequestMethod.Get, "/request-info", request =>
{
    StringBuilder sb = new StringBuilder();
    sb.Append("<h1>Информация за заявката</h1>");
    sb.Append($"<p><b>Метод:</b> {request.RequestMethod}</p>");
    sb.Append($"<p><b>URL:</b> {WebUtility.HtmlEncode(request.Url)}</p>");
    sb.Append($"<p><b>Path:</b> {WebUtility.HtmlEncode(request.Path)}</p>");
    sb.Append("<h2>Query параметри</h2><ul>");
    foreach (var pair in request.QueryData)
    {
        sb.Append($"<li>{WebUtility.HtmlEncode(pair.Key)} = {WebUtility.HtmlEncode(pair.Value.ToString())}</li>");
    }
    sb.Append("</ul><h2>Headers</h2>");
    sb.Append($"<pre>{WebUtility.HtmlEncode(request.Headers.ToString())}</pre>");

    return new HtmlResult(Page("Заявка", sb.ToString()));
});

// POST /contact -> обработва формата от contact.html
routes.Add(HttpRequestMethod.Post, "/contact", request =>
{
    string name = request.FormData.GetValueOrDefault("name")?.ToString() ?? "";
    string message = request.FormData.GetValueOrDefault("message")?.ToString() ?? "";

    Console.WriteLine($"  Ново съобщение от {name}: {message}");

    return new HtmlResult(Page("Благодарим",
        $"<h1>Благодарим, {WebUtility.HtmlEncode(name)}!</h1>" +
        $"<p>Получихме съобщението: „{WebUtility.HtmlEncode(message)}“</p>"));
});

// GET /home -> пренасочва към началната страница
routes.Add(HttpRequestMethod.Get, "/home", request => new RedirectResult("/"));

// 3) Папката със статичните файлове е до .exe файла (bin\Debug\net10.0\wwwroot).
string wwwroot = Path.Combine(AppContext.BaseDirectory, "wwwroot");

// 4) Стартираме сървъра на порт 8000.
Server server = new Server(8000, routes, wwwroot);
await server.RunAsync();

// Малка помощна функция, която "обвива" съдържанието в цяла HTML страница.
static string Page(string title, string body) =>
    $"<!DOCTYPE html><html lang=\"bg\"><head><meta charset=\"utf-8\"><title>{title}</title>" +
    "<link rel=\"stylesheet\" href=\"/css/style.css\"></head><body>" +
    "<nav><a href=\"/\">Начало</a><a href=\"/about.html\">За нас</a><a href=\"/contact.html\">Контакти</a></nav>" +
    $"<main>{body}<p><a href=\"/\">&larr; Обратно</a></p></main></body></html>";
