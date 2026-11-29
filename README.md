# Mini HTTP Server – подробно обяснение

Учебен HTTP сървър на C# (.NET 10), написан без ASP.NET. Той приема връзки от браузъра, разбира HTTP заявката и връща HTML страници.

## Как да го стартирате

1. Изтеглете (клонирайте) хранилището.
2. Отворете `MiniServer/MiniServer.sln` с Visual Studio 2026.
3. В Solution Explorer: десен бутон върху `MiniServer.WebServer` → Set as Startup Project.
4. Натиснете F5 (или Ctrl+F5).
5. Отворете браузър на адрес `http://localhost:8000/`.

От команден ред (от главната папка на хранилището): `dotnet run --project MiniServer/MiniServer.WebServer`.

Ако Windows Firewall попита за достъп – разрешете (сървърът слуша само на 127.0.0.1, т.е. само на вашия компютър).

## Какво е HTTP накратко

Браузърът и сървърът си говорят с обикновен текст през TCP връзка.

Заявка (от браузъра към сървъра):

```
GET /hello?name=Nikola HTTP/1.1      <- request line: метод, URL, протокол
Host: localhost:8000                 <- headers (Ключ: Стойност)
Accept: text/html
                                     <- празен ред (\r\n) = край на headers
name=...&message=...                 <- тяло (само при POST)
```

Отговор (от сървъра към браузъра):

```
HTTP/1.1 200 Ok                      <- протокол, статус код, статус
Content-Type: text/html; charset=utf-8
Content-Length: 120
                                     <- празен ред
<h1>Здравей</h1>                     <- съдържание
```

Целият проект прави едно нещо: превръща първия текст в C# обект (`HttpRequest`), решава какво да отговори и превръща отговора (`HttpResponse`) обратно в текст/байтове.

## Структура на решението

```
MiniServer/
├── MiniServer.sln                      Solution файлът (отваря се с VS)
├── MiniServer.HTTP/                    Библиотека (Class Library) – "езикът HTTP"
│   ├── Common/
│   │   ├── GlobalConstants.cs          Константи: "HTTP/1.1", "Host", "\r\n"
│   │   └── CoreValidator.cs            Проверки за null / празен текст
│   ├── Enums/
│   │   ├── HttpRequestMethod.cs        Get, Post, Put, Delete
│   │   └── HttpResponseStatusCode.cs   200, 201, 302, 303, 400, 401, 403, 404, 500
│   ├── Exceptions/
│   │   ├── BadRequestException.cs      Грешна заявка -> 400
│   │   └── InternalServerErrorException.cs  Грешка в сървъра -> 500
│   ├── Extensions/
│   │   └── StringExtensions.cs         Capitalize(): "GET" -> "Get"
│   ├── Headers/
│   │   ├── HttpHeader.cs               Един header (Key, Value)
│   │   ├── IHttpHeaderCollection.cs    Интерфейс на колекцията
│   │   └── HttpHeaderCollection.cs     Dictionary с всички headers
│   ├── Requests/
│   │   ├── IHttpRequest.cs             Интерфейс на заявката
│   │   └── HttpRequest.cs              ПАРСВАНЕ на текста на заявката
│   └── Responses/
│       ├── IHttpResponse.cs            Интерфейс на отговора
│       └── HttpResponse.cs             Сглобяване на отговора в байтове
│
└── MiniServer.WebServer/               Конзолно приложение – самият сървър
    ├── Program.cs                      Входна точка: маршрути + стартиране
    ├── Server.cs                       TcpListener – приема връзки на порт 8000
    ├── ConnectionHandler.cs            Обработва една връзка (чете, отговаря)
    ├── StaticFileHandler.cs            Сервира файлове от wwwroot
    ├── Routing/
    │   ├── IServerRoutingTable.cs
    │   └── ServerRoutingTable.cs       "Метод + път -> функция"
    ├── Results/
    │   ├── HtmlResult.cs               Готов HTML отговор
    │   ├── TextResult.cs               Готов текстов отговор (за грешки)
    │   ├── RedirectResult.cs           Пренасочване (303 + Location)
    │   └── FileResult.cs               Отговор със съдържание на файл
    └── wwwroot/                        СТАТИЧНИ ФАЙЛОВЕ
        ├── index.html
        ├── about.html
        ├── contact.html                Форма с method="post"
        └── css/style.css
```

Защо са два проекта: `MiniServer.HTTP` знае само как изглежда HTTP (заявки, отговори, headers), но не знае нищо за мрежата. `MiniServer.WebServer` използва тази библиотека и добавя мрежата, маршрутите и файловете. Така HTTP частта може да се преизползва – в следващите упражнения върху нея се прави малък MVC Framework.

## Пътят на една заявка стъпка по стъпка

Пример: в браузъра пишете `http://localhost:8000/hello?name=Nikola`.

1. **Server.cs** – `TcpListener` чака на 127.0.0.1:8000. `AcceptSocketAsync()` връща `Socket` за новия клиент. Сървърът пуска `Task.Run(...)`, за да обработи клиента паралелно, и веднага чака следващия.
2. **ConnectionHandler.ReadRequestAsync()** – чете байтове от сокета на парчета по 1024, докато не види `\r\n\r\n` (край на headers). Ако има `Content-Length` (при POST), продължава да чете, докато не получи цялото тяло. Превръща байтовете в текст (UTF-8).
3. **new HttpRequest(text)** – парсва текста (виж по-долу). Ако нещо е грешно, хвърля `BadRequestException`.
4. **ConnectionHandler.HandleRequest()** – решава кой отговаря:
   - има ли маршрут за `Get` + `/hello` в `ServerRoutingTable`? Да → извиква функцията от `Program.cs`;
   - ако няма маршрут и е GET → `StaticFileHandler` търси файл в `wwwroot`;
   - ако и файл няма → 404 страница.
5. Функцията от `Program.cs` чете `request.QueryData["name"]` и връща `new HtmlResult("<h1>Здравей, Nikola!</h1>")`.
6. **HttpResponse.GetBytes()** – сглобява `HTTP/1.1 200 Ok` + headers + празен ред + съдържанието в един `byte[]`.
7. **PrepareResponseAsync()** – изпраща байтовете през сокета. После връзката се затваря (`finally`).
8. Ако някъде е хвърлена грешка: `BadRequestException` → отговор 400, всяка друга → отговор 500. Сървърът не спира да работи.

## Обяснение клас по клас

### Common

**GlobalConstants** – статичен клас с три константи. Вместо да пишем `"HTTP/1.1"` на пет места, пишем `GlobalConstants.HttpOneProtocolFragment`. Ако се промени – сменяме на едно място. `HttpNewLine = "\r\n"`, защото HTTP стандартът изисква CR+LF, а не само `\n`.

**CoreValidator** – два статични метода:
- `ThrowIfNull(obj, name)` – ако обектът е `null`, хвърля `ArgumentNullException`.
- `ThrowIfNullOrEmpty(text, name)` – ако текстът е `null` или `""`, хвърля `ArgumentException`.

Използват се в началото на конструктори и методи ("guard clauses"), за да хванем грешката веднага, а не по-късно.

### Enums

**HttpRequestMethod** – `Get, Post, Put, Delete`. Имената са с главна буква и останалите малки, затова при парсване `"GET"` се превръща в `"Get"` с `Capitalize()`.

**HttpResponseStatusCode** – всяко име има число: `Ok = 200`, `NotFound = 404` и т.н. `(int)StatusCode` дава числото, а `StatusCode.ToString()` дава името. Така се получава редът `HTTP/1.1 404 NotFound`.

### Exceptions

**BadRequestException** – наследява `Exception`. Има два конструктора: без параметри (със съобщение по подразбиране „The Request was malformed or contains unsupported elements.“) и със собствено съобщение. `: this(...)` и `: base(...)` извикват друг конструктор – съответно в същия клас и в базовия.

**InternalServerErrorException** – същото, със съобщение „The Server has encountered an error.“

### Extensions

**StringExtensions.Capitalize()** – extension метод. Ключовата дума `this` пред първия параметър (`this string text`) позволява да го извикваме като метод на самия низ: `"GET".Capitalize()` → `"Get"`. Реализация: `char.ToUpper(text[0]) + text.Substring(1).ToLower()`.

### Headers

**HttpHeader** – `Key` и `Value` само за четене (`{ get; }`), задават се в конструктора. `ToString()` връща `"Key: Value"` – точно както се пише в HTTP.

**IHttpHeaderCollection** – интерфейс с `AddHeader`, `ContainsHeader`, `GetHeader`. Интерфейсът описва „какво може“, а класът – „как го прави“. Останалият код работи с интерфейса.

**HttpHeaderCollection** – вътре има `Dictionary<string, HttpHeader>`. Защо Dictionary: търсенето по ключ е мигновено (O(1)), не трябва да обхождаме списък.
- `AddHeader` – `headers[header.Key] = header` (ако има същия ключ, го заменя).
- `ContainsHeader` – `ContainsKey`.
- `GetHeader` – `TryGetValue`; ако няма такъв – връща `null`.
- `ToString` – `string.Join("\r\n", headers.Values)` – всички headers, всеки на нов ред.

### Requests – най-важната част

**IHttpRequest** – свойствата на заявката: `Path`, `Url`, `FormData`, `QueryData`, `Headers`, `RequestMethod`.

**HttpRequest** – конструкторът създава празните речници и колекцията от headers и вика `ParseRequest(requestString)`. Свойствата имат `private set` – отвън могат само да се четат, задават се само при парсването.

Методите, в реда, в който се изпълняват:

| Метод | Какво прави | Пример |
|---|---|---|
| `ParseRequest` | Дели текста на редове по `\r\n`, взима първия ред и го дели по интервал. После вика останалите методи. | `"GET /a?x=1 HTTP/1.1"` → `["GET", "/a?x=1", "HTTP/1.1"]` |
| `IsValidRequestLine` | Точно 3 части и третата е `HTTP/1.1`. Иначе → `BadRequestException`. | `HTTP/1.0` → 400 |
| `ParseRequestMethod` | `Enum.TryParse(requestLine[0].Capitalize(), ...)` – без switch/if, както изисква заданието. Непознат метод → 400. | `"POST"` → `HttpRequestMethod.Post` |
| `ParseRequestUrl` | `Url = requestLine[1]` | `/home/index?search=nissan#hashtag` |
| `ParseRequestPath` | Дели URL по `?` и `#`, взима първата част. | → `/home/index` |
| `ParseHeaders` | Обхожда редовете след първия до празен ред. Всеки ред се дели на първото `": "` (на 2 части, защото `Host: localhost:8000` има още едно `:`). Ако липсва `Host` → 400. | `Accept: text/plain` → `HttpHeader("Accept", "text/plain")` |
| `ParseCookies` | Празен засега – бисквитките са в следващо упражнение. | – |
| `ParseRequestParameters` | „Обвиващ“ метод – вика двата метода отдолу. | – |
| `ParseQueryParameters` | Ако няма `?` – нищо. Иначе взима частта между `?` и `#`, дели по `&`, после всеки параметър по `=`. Проверява с `IsValidRequestQueryString`. | `search=nissan&category=SUV` → `QueryData["search"] = "nissan"` |
| `ParseFormDataParameters` | Последният ред на заявката е тялото. Ако е празно (GET) – нищо. Иначе същото като query. | `username=pesho&password=12345` → `FormData` |
| `FillDictionary` | Помощен метод: `key=value` → речник. `WebUtility.UrlDecode` превръща `%D0%9D...` в кирилица и `+` в интервал. | `Zdr+kak+si` → `Zdr kak si` |

Fragment-ът (`#hashtag`) не се пази – той се използва само в браузъра и сървърът не се интересува от него.

### Responses

**IHttpResponse** – `StatusCode`, `Headers`, `Content` (байтове), `AddHeader`, `GetBytes`.

**HttpResponse**
- Празният конструктор създава колекцията от headers и празен `Content = new byte[0]` (за да не е `null`).
- Конструкторът със `statusCode` първо вика празния (`: this()`), после задава статуса.
- `ToString()` – с `StringBuilder` сглобява: `HTTP/1.1 200 Ok` + `\r\n` + всички headers + `\r\n` + празен ред `\r\n`.
- `GetBytes()` – превръща `ToString()` в байтове (UTF-8) и „долепя“ след тях байтовете на `Content` с `Buffer.BlockCopy`. Защо байтове, а не текст: съдържанието може да е картинка, която не е текст.

### WebServer проектът

**Server.cs** – `TcpListener` отваря порт 8000 на `127.0.0.1`. Безкраен цикъл: `await AcceptSocketAsync()` чака клиент; `Task.Run` го обработва в отделна задача. `async/await` значи, че докато чакаме мрежата, нишката не е блокирана.

**ConnectionHandler.cs** – един обект за една връзка. `ProcessRequestAsync()` има `try / catch (BadRequestException) / catch (Exception) / finally`:
- `try` – чете, парсва, отговаря;
- първият `catch` – 400 със съобщението на грешката;
- вторият `catch` – 500;
- `finally` – винаги затваря сокета, дори при грешка.

Редът на `catch` блоковете е важен: по-специфичната грешка трябва да е първа, иначе `Exception` би хванал всичко.

**Routing/ServerRoutingTable.cs** – речник от речници:
```
Get  -> { "/hello" -> функция, "/time" -> функция, ... }
Post -> { "/contact" -> функция }
```
`Func<IHttpRequest, IHttpResponse>` е тип „функция, която приема заявка и връща отговор“. В `Program.cs` такива функции се пишат като ламбда: `request => new HtmlResult("...")`. `StringComparer.OrdinalIgnoreCase` прави `/Hello` и `/hello` един и същ маршрут.

**StaticFileHandler.cs** – това е „сервирането на статични HTML файлове“ от темата:
1. `/` или път завършващ на `/` → добавя `index.html`.
2. Комбинира пътя с папката `wwwroot`.
3. Защита: ако крайният път излиза извън `wwwroot` (напр. `/../../Windows/win.ini`), връща `null` → 404. Без тази проверка някой би могъл да чете всякакви файлове от компютъра ви.
4. Ако файлът съществува – чете го като байтове и избира `Content-Type` по разширението (`.html` → `text/html`, `.css` → `text/css`, `.png` → `image/png`...). Без правилен `Content-Type` браузърът не знае дали да покаже HTML или да свали файла.

**Results/** – готови наследници на `HttpResponse`, за да не пишем всеки път headers на ръка:
- `HtmlResult` – HTML + `Content-Type: text/html; charset=utf-8` + `Content-Length`;
- `TextResult` – обикновен текст (за грешки);
- `RedirectResult` – статус 303 + `Location: /нов-адрес`; браузърът сам отива там;
- `FileResult` – байтове на файл + подаден `Content-Type`.

`charset=utf-8` е важен за кирилицата – без него браузърът може да покаже „йероглифи“.

**Program.cs** – тук „конфигурирате“ сървъра:
- създава `ServerRoutingTable` и добавя маршрути;
- намира `wwwroot` до `.exe` файла (`AppContext.BaseDirectory`);
- стартира `Server` на порт 8000.

В `.csproj` има `CopyToOutputDirectory`, който копира `wwwroot` в `bin\Debug\net10.0\wwwroot` при всеки build – затова сървърът намира файловете.

## Маршрути за тест

| Адрес | Какво се случва |
|---|---|
| `/` | статичен `wwwroot/index.html` |
| `/about.html` | статичен файл |
| `/contact.html` | форма → изпраща POST към `/contact` |
| `POST /contact` | чете `FormData["name"]` и `FormData["message"]` |
| `/hello?name=Никола` | чете `QueryData["name"]` |
| `/time` | динамично време |
| `/request-info?search=nissan&category=SUV` | показва как е парсната заявката (метод, path, query, headers) |
| `/home` | 303 пренасочване към `/` |
| `/kakvoto-i-da-e` | 404 |

В конзолата на сървъра се отпечатва всяка заявка, напр. `[14:05:12] GET /hello?name=...`.

## Как да добавите своя страница

Статична – просто сложете файл в `wwwroot`, напр. `wwwroot/galeriya.html`, и отворете `http://localhost:8000/galeriya.html`. Ако добавяте файла от Visual Studio, той автоматично се копира (правилото `wwwroot\**\*` в `.csproj`).

Динамична – в `Program.cs` преди `server.RunAsync()`:

```csharp
routes.Add(HttpRequestMethod.Get, "/sbor", request =>
{
    int a = int.Parse(request.QueryData["a"].ToString());
    int b = int.Parse(request.QueryData["b"].ToString());
    return new HtmlResult($"<h1>{a} + {b} = {a + b}</h1>");
});
```

Отворете `http://localhost:8000/sbor?a=3&b=4`.

## Чести проблеми

- **„Address already in use“ / порт зает** – сървърът вече работи в друг прозорец или порт 8000 е зает. Затворете стария процес или сменете порта в `Program.cs`.
- **404 за index.html** – проверете дали файловете са в `MiniServer.WebServer/wwwroot` и направете Rebuild.
- **Кирилицата в конзолата е „????“** – `Console.OutputEncoding = Encoding.UTF8` в `Program.cs` го оправя; в старата конзола на Windows може да се наложи шрифт, който поддържа кирилица.
- **Browser показва 400** – заявката не отговаря на правилата (протокол различен от HTTP/1.1, липсващ `Host`, непознат метод). Това е очаквано поведение.
