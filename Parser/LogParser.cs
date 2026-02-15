using LogsResearch.Model;
using System.Text.RegularExpressions;

namespace LogsResearch.Parser
{
    public class LogParser : ILogParser
    {
        private static readonly Regex LogRegex = new Regex(
            @"^(?<month>\d{2})-(?<day>\d{2})\s(?<time>\S+)\s+(?<pid>\d+)\s+(?<tid>\d+)\s+(?<level>\S)\s+(?<tag>[^:]+):\s*(?<message>.*)$",
            RegexOptions.Compiled);

        public bool TryParse(string line, out LogEntry entry)
        {
            entry = null;
            var match = LogRegex.Match(line);
            if (!match.Success) return false;

            var month = int.Parse(match.Groups["month"].Value);
            var day = int.Parse(match.Groups["day"].Value);
            var time = match.Groups["time"].Value;
            // Предполагаем текущий год, можно брать из файла или системы
            var year = DateTime.Now.Year;
            if (month == 1 && DateTime.Now.Month == 12) year++; // аккуратно с переходом года
            var timestampStr = $"{year}-{month:D2}-{day:D2} {time}";
            if (!DateTime.TryParse(timestampStr, out var timestamp))
                return false;

            entry = new LogEntry
            {
                Timestamp = timestamp,
                ProcessId = int.Parse(match.Groups["pid"].Value),
                ThreadId = int.Parse(match.Groups["tid"].Value),
                Level = match.Groups["level"].Value,
                Tag = match.Groups["tag"].Value,
                Message = match.Groups["message"].Value.Trim()
            };
            return true;
        }
    }
}
