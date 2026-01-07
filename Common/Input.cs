using System.Globalization;
using System.Text.RegularExpressions;

namespace KomunaliniuP.Common
{
    public static class Input
    {
        public static string Required(TextBox tb, string fieldName)
        {
            var s = (tb.Text ?? "").Trim();
            if (s.Length == 0)
                throw new ArgumentException($"Laukas \"{fieldName}\" yra privalomas.");
            return s;
        }

        public static string Optional(TextBox tb) => (tb.Text ?? "").Trim();

        public static int RequiredInt(TextBox tb, string fieldName)
        {
            var s = Required(tb, fieldName);
            if (!int.TryParse(s, out var val))
                throw new ArgumentException($"Laukas \"{fieldName}\" turi būti sveikas skaičius.");
            return val;
        }

        public static decimal RequiredDecimal(TextBox tb, string fieldName)
        {
            var s = Required(tb, fieldName);

            s = s.Replace(',', '.');

            if (!decimal.TryParse(s, NumberStyles.Number, CultureInfo.InvariantCulture, out var val))
                throw new ArgumentException($"Laukas \"{fieldName}\" turi būti skaičius (pvz. 12.50).");
            return val;
        }
        public static string Email(TextBox tb, string fieldName)
        {
            var s = Required(tb, fieldName);
            if (!Regex.IsMatch(s, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
                throw new ArgumentException($"Laukas \"{fieldName}\" turi būti teisingas el. paštas.");
            return s;
        }
        public static string Phone(TextBox tb, string fieldName)
        {
            var s = Required(tb, fieldName);
            var digits = Regex.Replace(s, @"\D", ""); 
            if (digits.Length < 8) throw new ArgumentException($"Laukas \"{fieldName}\" turi būti teisingas tel. numeris.");
            return digits;
        }
    }
}
