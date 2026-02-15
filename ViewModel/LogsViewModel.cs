using LogsResearch.Model;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace LogsResearch.ViewModel
{
    public class LogsViewModel
    {
        public List<LogEntry> LogEntries { get; set; }

        // Параметры фильтрации
        public string LevelFilter { get; set; }
        public string TagFilter { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

        // Для выпадающего списка уровней (опционально)
        public SelectList LevelOptions { get; set; }
    }
}
