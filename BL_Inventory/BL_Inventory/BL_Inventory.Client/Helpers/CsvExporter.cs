using System.Globalization;
using System.Text;

namespace BL_Inventory.Client.Helpers
{
    public static class CsvExporter
    {
        public static string GenerateCsv<T>(
            IEnumerable<T> items,
            params (string Header, Func<T, object?> ValueSelector)[] columns)
        {
            var sb = new StringBuilder();

            // Header row
            sb.AppendLine(string.Join(";", columns.Select(c => EscapeCsvField(c.Header))));

            // Data rows
            foreach (var item in items)
            {
                var values = columns.Select(col =>
                {
                    var rawValue = col.ValueSelector(item);
                    var formatted = rawValue switch
                    {
                        null => string.Empty,
                        DateTime dt => dt.ToLocalTime().ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                        DateOnly d => d.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture),
                        decimal dec => dec.ToString("0.00", CultureInfo.InvariantCulture),
                        _ => rawValue.ToString() ?? string.Empty
                    };

                    return EscapeCsvField(formatted);
                });

                sb.AppendLine(string.Join(";", values));
            }

            return sb.ToString();
        }

        private static string EscapeCsvField(string field)
        {
            if (field.Contains(';') || field.Contains(',') || field.Contains('"') || field.Contains('\n') || field.Contains('\r'))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }

            return field;
        }
    }
}
