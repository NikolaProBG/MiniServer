namespace MiniServer.HTTP.Enums
{
    // HTTP методите, които сървърът поддържа.
    // В заявката те идват с главни букви (GET), затова при парсване
    // използваме Capitalize() -> "Get", за да съвпаднат с имената тук.
    public enum HttpRequestMethod
    {
        Get,
        Post,
        Put,
        Delete
    }
}
