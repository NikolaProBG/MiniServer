using MiniServer.HTTP.Common;

namespace MiniServer.HTTP.Extensions
{
    // Extension методите "добавят" нови методи към съществуващ тип.
    // Благодарение на "this string" можем да пишем "GET".Capitalize().
    public static class StringExtensions
    {
        // Първата буква става главна, а всички останали - малки.
        // Пример: "GET" -> "Get", "pOST" -> "Post".
        public static string Capitalize(this string text)
        {
            CoreValidator.ThrowIfNullOrEmpty(text, nameof(text));

            return char.ToUpper(text[0]) + text.Substring(1).ToLower();
        }
    }
}
