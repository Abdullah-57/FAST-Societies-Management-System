using System;
using System.Data;
using System.Text;

namespace FastSocietiesManagement.Services
{
    public class ReportService
    {
        public string GenerateCsvFromDataTable(DataTable table)
        {
            if (table == null || table.Columns.Count == 0)
                return string.Empty;

            StringBuilder sb = new StringBuilder();

            // Append headers
            string[] columnNames = new string[table.Columns.Count];
            for (int i = 0; i < table.Columns.Count; i++)
            {
                columnNames[i] = EscapeCsvField(table.Columns[i].ColumnName);
            }
            sb.AppendLine(string.Join(",", columnNames));

            // Append data
            foreach (DataRow row in table.Rows)
            {
                string[] fields = new string[table.Columns.Count];
                for (int i = 0; i < table.Columns.Count; i++)
                {
                    fields[i] = EscapeCsvField(row[i]?.ToString());
                }
                sb.AppendLine(string.Join(",", fields));
            }

            return sb.ToString();
        }

        private string EscapeCsvField(string field)
        {
            if (string.IsNullOrEmpty(field))
                return "";
            
            if (field.Contains(",") || field.Contains("\"") || field.Contains("\r") || field.Contains("\n"))
            {
                return $"\"{field.Replace("\"", "\"\"")}\"";
            }
            return field;
        }
    }
}
