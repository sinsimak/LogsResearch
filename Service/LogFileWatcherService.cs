using LogsResearch.Model;
using LogsResearch.Parser;
using System.Threading.Channels;

namespace LogsResearch.Service
{
    public class LogFileWatcherService : BackgroundService
    {
        private readonly ILogger<LogFileWatcherService> _logger;
        private readonly IConfiguration _configuration;
        private readonly IServiceProvider _services;
        private readonly Channel<string> _fileChannel;

        public LogFileWatcherService(ILogger<LogFileWatcherService> logger, IConfiguration configuration, IServiceProvider services)
        {
            _logger = logger;
            _configuration = configuration;
            _services = services;
            _fileChannel = Channel.CreateUnbounded<string>();
            _logger.LogInformation("LogFileWatcherService инициализирован");
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            var watcher = new FileSystemWatcher(_configuration["LogFolderPath"] ?? @"C:\Logs\1")
            {
                NotifyFilter = NotifyFilters.FileName | NotifyFilters.CreationTime,
                Filter = "*.*"
            };
            watcher.Created += OnFileCreated;
            watcher.EnableRaisingEvents = true;

            _logger.LogInformation("Запускается ProcessFileQueueAsync");
            // Запускаем обработчик очереди
            await ProcessFileQueueAsync(stoppingToken);
        }

        private void OnFileCreated(object sender, FileSystemEventArgs e)
        {
            _fileChannel.Writer.TryWrite(e.FullPath);
            _logger.LogInformation("Файл добавлен в очередь: {Path}", e.FullPath);
        }

        private async Task ProcessFileQueueAsync(CancellationToken stoppingToken)
        {
            var reader = _fileChannel.Reader;
            await foreach (var filePath in reader.ReadAllAsync(stoppingToken))
            {
                try
                {
                    using var scope = _services.CreateScope();
                    var dbContext = scope.ServiceProvider.GetRequiredService<AppDbContext>();
                    var parser = scope.ServiceProvider.GetRequiredService<ILogParser>(); // сервис парсинга

                    _logger.LogInformation($"Запускается ProcessFileAsync для файла {filePath}");
                    await ProcessFileAsync(filePath, dbContext, parser, stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Ошибка обработки файла {Path}", filePath);
                }
            }
        }

        private async Task ProcessFileAsync(string filePath, AppDbContext dbContext, ILogParser parser, CancellationToken token)
        {
            var lines = await File.ReadAllLinesAsync(filePath, token);
            var entries = new List<LogEntry>();

            foreach (var line in lines)
            {
                if (parser.TryParse(line, out var entry))
                    entries.Add(entry);
            }

            if (entries.Any())
            {
                await dbContext.LogEntries.AddRangeAsync(entries, token);
                await dbContext.SaveChangesAsync(token);
                _logger.LogInformation("Файл {Path} обработан, добавлено {Count} записей", filePath, entries.Count);
            }

            // Опционально: переместить или удалить обработанный файл
            File.Move(filePath, Path.Combine(Path.GetDirectoryName(filePath), "processed", Path.GetFileName(filePath)));
        }
    }
}
