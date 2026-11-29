namespace MiniServer.HTTP.Exceptions
{
    // Хвърля се при грешка, която сървърът не е очаквал.
    // Сървърът я превръща в "500 Internal Server Error".
    public class InternalServerErrorException : Exception
    {
        private const string InternalServerErrorExceptionDefaultMessage =
            "The Server has encountered an error.";

        public InternalServerErrorException()
            : this(InternalServerErrorExceptionDefaultMessage)
        {
        }

        public InternalServerErrorException(string message)
            : base(message)
        {
        }
    }
}
