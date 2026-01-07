namespace KomunaliniuP.Common
{
    public static class SearchHelper
    {

        public static string ToLikeContains(string? input)
        {
            var s = (input ?? "").Trim();
            if (s.Length == 0) return "%";
            return "%" + s + "%";
        }

        public static bool IsEmpty(string? input)
            => string.IsNullOrWhiteSpace(input);
    }
}
