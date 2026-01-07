using System.Data;

namespace KomunaliniuP.Common
{
    internal class SortLogic
    {
        private readonly DataGridView _grid;
        private readonly ComboBox _combo;
        private readonly Dictionary<string, string> _sortMap;


        public SortLogic(DataGridView grid, ComboBox combo, Dictionary<string, string> sortMap)
        {
            _grid = grid;
            _combo = combo;
            _sortMap = sortMap;
        }

        public void ApplySort(DataTable? table)
        {
            if (table == null) return;

            string selected = (_combo.SelectedItem?.ToString() ?? "").Trim();
            if (!_sortMap.TryGetValue(selected, out var sortExpr))
                return;

            var view = new DataView(table)
            {
                Sort = sortExpr
            };

            _grid.DataSource = view;
        }
    }
}
