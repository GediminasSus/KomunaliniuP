using System.Data;

namespace KomunaliniuP.UI
{
    internal class GridSearch
    {
        public static void Apply(DataGridView grid, string text, string[]? columnsToSearch = null)
        {
            if (grid.DataSource == null) return;

            string q = (text ?? "").Trim();

            if (q.Length == 0)
            {
                if (grid.DataSource is DataView dv0)
                    dv0.RowFilter = "";
                return;
            }

            DataView view = grid.DataSource switch
            {
                DataView dv => dv,
                DataTable dt => dt.DefaultView,
                _ => null
            };

            if (view == null) return;

            string safe = q.Replace("'", "''").Replace("[", "[[]").Replace("%", "[%]");

            var cols = columnsToSearch;
            if (cols == null || cols.Length == 0)
            {
                cols = view.Table.Columns
                    .Cast<DataColumn>()
                    .Where(c => c.DataType == typeof(string))
                    .Select(c => c.ColumnName)
                    .ToArray();
            }

            if (cols.Length == 0) return;

            string filter = string.Join(" OR ",
                cols.Select(c => $"[{c}] LIKE '%{safe}%'"));

            view.RowFilter = filter;

            if (grid.DataSource is DataTable)
                grid.DataSource = view;
        }

        public static void Clear(DataGridView grid)
        {
            Apply(grid, "");
        }
    }
}
