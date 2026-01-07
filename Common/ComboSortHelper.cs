namespace KomunaliniuP.Common
{
    public static class ComboSortHelper
    {
        public static Sort GetSort(
            ComboBox combo,
            Dictionary<string, Sort> map,
            Sort defaultSort)
        {
            var selected = (combo.SelectedItem?.ToString() ?? "")
                .Trim()
                .Replace(" ", "")
                .Replace("\u00A0", "")
                .ToLowerInvariant();

            return map.TryGetValue(selected, out var sort)
                ? sort
                : defaultSort;
        }
    }
}

