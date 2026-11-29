namespace MiniServer.HTTP.Common
{
    // Помощен клас за проверка на аргументи.
    // Ако нещо е null или празно, веднага хвърляме грешка,
    // вместо програмата да "гръмне" по-късно на неочаквано място.
    public class CoreValidator
    {
        // Хвърля ArgumentNullException, ако обектът е null.
        public static void ThrowIfNull(object obj, string name)
        {
            if (obj == null)
            {
                throw new ArgumentNullException(name);
            }
        }

        // Хвърля ArgumentException, ако текстът е null или "".
        public static void ThrowIfNullOrEmpty(string text, string name)
        {
            if (string.IsNullOrEmpty(text))
            {
                throw new ArgumentException($"{name} cannot be null or empty.", name);
            }
        }
    }
}
