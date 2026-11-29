namespace MiniServer.HTTP.Exceptions
{
    // Хвърля се, когато заявката е грешна: непознат метод, грешен протокол,
    // липсващ Host header и т.н. Сървърът я превръща в "400 Bad Request".
    public class BadRequestException : Exception
    {
        private const string BadRequestExceptionDefaultMessage =
            "The Request was malformed or contains unsupported elements.";

        // Конструктор със съобщение по подразбиране.
        public BadRequestException()
            : this(BadRequestExceptionDefaultMessage)
        {
        }

        // Конструктор с наше собствено съобщение.
        public BadRequestException(string message)
            : base(message)
        {
        }
    }
}
