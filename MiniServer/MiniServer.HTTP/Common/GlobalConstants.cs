namespace MiniServer.HTTP.Common
{
    // Статичен клас с константи, които се използват в целия проект.
    // Така не пишем един и същ текст на много места ("magic strings").
    public static class GlobalConstants
    {
        // Единственият протокол, който сървърът поддържа.
        public const string HttpOneProtocolFragment = "HTTP/1.1";

        // Името на задължителния header "Host".
        public const string HostHeaderKey = "Host";

        // В HTTP редовете се разделят с \r\n (CRLF), а не само с \n.
        public const string HttpNewLine = "\r\n";
    }
}
