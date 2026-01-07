using System.Data;

namespace KomunaliniuP.Common
{
    public static class FormBinder
    {
        public static void Text(TextBox tb, DataRow row, string column)
        {
            if (row.Table.Columns.Contains(column) && row[column] != DBNull.Value)
                tb.Text = row[column].ToString();
            else
                tb.Text = string.Empty;
        }

        public static void Clear(params TextBox[] boxes)
        {
            foreach (var tb in boxes)
                tb.Text = string.Empty;
        }
    }
}
