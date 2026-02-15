namespace LogsResearch.Model
{
    public class LogEntry
    {
        public int Id { get; set; }
        // Дата и время из первых двух полей: месяц-день и время
        public DateTime Timestamp { get; set; }
        // Число после временной метки
        public int ProcessId { get; set; }
        // Следующее число
        public int ThreadId { get; set; }
        // Буква уровня: D, I и т.д.
        public string Level { get; set; }
        // Текст до двоеточия, например "RestrictionPolicy"
        public string Tag { get; set; }
        // Оставшаяся часть строки после тега
        public string Message { get; set; } = string.Empty;
    }
}
