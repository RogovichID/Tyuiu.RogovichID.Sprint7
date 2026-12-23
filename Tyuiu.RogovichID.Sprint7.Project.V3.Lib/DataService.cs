using System.Globalization;
using System.Text;

namespace Tyuiu.RogovichID.Sprint7.Project.V3.Lib
{
    public class DataService
    {
        private static readonly string[] CsvHeaders =
        {
            "Id", "Category", "Code", "Name", "FullName", "Address", "Position",
            "Hours", "ControlType", "Section", "Head", "RoomNumber", "Subject", "Teacher"
        };

        public List<RecordData> LoadFromCsv(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Путь к файлу не задан.", nameof(path));
            if (!File.Exists(path))
                throw new FileNotFoundException("CSV-файл не найден.", path);

            string[] lines = File.ReadAllLines(path, Encoding.UTF8);
            List<RecordData> result = new();
            if (lines.Length == 0)
                return result;

            List<string> header = ParseCsvLine(lines[0]);
            bool hasHeader = header.Count > 0 && header[0].Equals("Id", StringComparison.OrdinalIgnoreCase);
            bool hasSplitClassroomFields = hasHeader && header.Any(x => x.Equals("Subject", StringComparison.OrdinalIgnoreCase));
            int startIndex = hasHeader ? 1 : 0;
            for (int i = startIndex; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i]))
                    continue;

                List<string> fields = ParseCsvLine(lines[i]);
                int requiredCount = hasSplitClassroomFields ? 14 : 13;
                if (fields.Count < requiredCount)
                    throw new FormatException($"Некорректная строка CSV: {i + 1}.");

                if (!int.TryParse(fields[0], NumberStyles.Integer, CultureInfo.InvariantCulture, out int id))
                    throw new FormatException($"Некорректный ID в строке {i + 1}.");
                if (!int.TryParse(fields[7], NumberStyles.Integer, CultureInfo.InvariantCulture, out int hours))
                    hours = 0;

                string subject = string.Empty;
                string teacher = string.Empty;
                if (hasSplitClassroomFields)
                {
                    subject = fields[12];
                    teacher = fields[13];
                }
                else
                {
                    string legacy = fields[12];
                    string[] parts = legacy.Split('—', 2, StringSplitOptions.TrimEntries);
                    if (parts.Length == 2) { teacher = parts[0]; subject = parts[1]; }
                    else subject = legacy;
                }

                result.Add(new RecordData
                {
                    Id = id,
                    Category = fields[1],
                    Code = fields[2],
                    Name = fields[3],
                    FullName = fields[4],
                    Address = fields[5],
                    Position = fields[6],
                    Hours = hours,
                    ControlType = fields[8],
                    Section = fields[9],
                    Head = fields[10],
                    RoomNumber = fields[11],
                    Subject = subject,
                    Teacher = teacher
                });
            }

            return result;
        }

        public void SaveToCsv(IEnumerable<RecordData> records, string path)
        {
            if (records == null)
                throw new ArgumentNullException(nameof(records));
            if (string.IsNullOrWhiteSpace(path))
                throw new ArgumentException("Путь к файлу не задан.", nameof(path));

            string? directory = Path.GetDirectoryName(path);
            if (!string.IsNullOrWhiteSpace(directory))
                Directory.CreateDirectory(directory);

            StringBuilder builder = new();
            builder.AppendLine(string.Join(",", CsvHeaders));

            foreach (RecordData record in records)
            {
                string[] fields =
                {
                    record.Id.ToString(CultureInfo.InvariantCulture),
                    record.Category,
                    record.Code,
                    record.Name,
                    record.FullName,
                    record.Address,
                    record.Position,
                    record.Hours.ToString(CultureInfo.InvariantCulture),
                    record.ControlType,
                    record.Section,
                    record.Head,
                    record.RoomNumber,
                    record.Subject,
                    record.Teacher
                };
                builder.AppendLine(string.Join(",", fields.Select(EscapeCsv)));
            }

            File.WriteAllText(path, builder.ToString(), new UTF8Encoding(true));
        }

        public void AddRecord(List<RecordData> records, RecordData record)
        {
            if (records == null)
                throw new ArgumentNullException(nameof(records));
            if (record == null)
                throw new ArgumentNullException(nameof(record));

            if (record.Id <= 0)
                record.Id = records.Count == 0 ? 1 : records.Max(item => item.Id) + 1;
            records.Add(record);
        }

        public bool UpdateRecord(List<RecordData> records, RecordData updatedRecord)
        {
            if (records == null)
                throw new ArgumentNullException(nameof(records));
            if (updatedRecord == null)
                throw new ArgumentNullException(nameof(updatedRecord));

            int index = records.FindIndex(item => item.Id == updatedRecord.Id);
            if (index < 0)
                return false;

            records[index] = updatedRecord;
            return true;
        }

        public bool DeleteRecord(List<RecordData> records, int id)
        {
            if (records == null)
                throw new ArgumentNullException(nameof(records));
            RecordData? record = records.FirstOrDefault(item => item.Id == id);
            if (record == null)
                return false;

            records.Remove(record);
            return true;
        }

        public List<RecordData> Search(IEnumerable<RecordData> records, string searchText)
        {
            if (records == null)
                throw new ArgumentNullException(nameof(records));
            if (string.IsNullOrWhiteSpace(searchText))
                return records.ToList();

            string query = searchText.Trim();
            return records.Where(record =>
                record.Category.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                record.Code.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                record.Name.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                record.FullName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                record.Address.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                record.Position.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                record.ControlType.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                record.Section.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                record.Head.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                record.RoomNumber.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                record.Subject.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                record.Teacher.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                record.Hours.ToString(CultureInfo.InvariantCulture).Contains(query, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        public List<RecordData> FilterByCategory(IEnumerable<RecordData> records, string category)
        {
            if (records == null)
                throw new ArgumentNullException(nameof(records));
            if (string.IsNullOrWhiteSpace(category) || category == "Все разделы")
                return records.ToList();

            return records.Where(record => record.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public List<RecordData> SortByName(IEnumerable<RecordData> records)
        {
            if (records == null)
                throw new ArgumentNullException(nameof(records));

            return records.OrderBy(record =>
                string.IsNullOrWhiteSpace(record.Name) ? record.FullName : record.Name,
                StringComparer.CurrentCultureIgnoreCase).ToList();
        }

        public StatisticsData GetStatistics(IEnumerable<RecordData> records)
        {
            if (records == null)
                throw new ArgumentNullException(nameof(records));

            List<RecordData> list = records.ToList();
            int[] hours = list.Where(record => record.Category == "Предмет" && record.Hours > 0)
                .Select(record => record.Hours).ToArray();

            return new StatisticsData
            {
                TotalRecords = list.Count,
                Teachers = list.Count(record => record.Category == "Преподаватель"),
                Subjects = list.Count(record => record.Category == "Предмет"),
                Departments = list.Count(record => record.Category == "Кафедра"),
                Classrooms = list.Count(record => record.Category == "Аудитория"),
                TotalHours = hours.Sum(),
                AverageHours = hours.Length == 0 ? 0 : Math.Round(hours.Average(), 3),
                MinHours = hours.Length == 0 ? 0 : hours.Min(),
                MaxHours = hours.Length == 0 ? 0 : hours.Max()
            };
        }

        public Dictionary<string, int> GetCategoryCounts(IEnumerable<RecordData> records)
        {
            if (records == null)
                throw new ArgumentNullException(nameof(records));

            return records.GroupBy(record => record.Category)
                .OrderBy(group => group.Key)
                .ToDictionary(group => group.Key, group => group.Count());
        }

        private static string EscapeCsv(string? value)
        {
            value ??= string.Empty;
            if (value.Contains('"'))
                value = value.Replace("\"", "\"\"");
            if (value.Contains(',') || value.Contains('"') || value.Contains('\n') || value.Contains('\r'))
                return $"\"{value}\"";
            return value;
        }

        private static List<string> ParseCsvLine(string line)
        {
            List<string> fields = new();
            StringBuilder current = new();
            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char character = line[i];

                if (character == '"')
                {
                    if (inQuotes && i + 1 < line.Length && line[i + 1] == '"')
                    {
                        current.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (character == ',' && !inQuotes)
                {
                    fields.Add(current.ToString());
                    current.Clear();
                }
                else
                {
                    current.Append(character);
                }
            }

            fields.Add(current.ToString());
            return fields;
        }
    }
}
