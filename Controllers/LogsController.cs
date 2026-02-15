using LogsResearch.Model;
using LogsResearch.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace LogsResearch.Controllers
{
    public class LogsController : Controller
    {
        private readonly AppDbContext _context;

        public LogsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: /Logs?levelFilter=I&tagFilter=Light&fromDate=...
        public async Task<IActionResult> Index(string levelFilter, string tagFilter, DateTime? fromDate, DateTime? toDate)
        {
            var query = _context.LogEntries.AsQueryable();

            if (!string.IsNullOrEmpty(levelFilter))
                query = query.Where(l => l.Level == levelFilter);
            if (!string.IsNullOrEmpty(tagFilter))
                query = query.Where(l => l.Tag.Contains(tagFilter));
            if (fromDate.HasValue)
                query = query.Where(l => l.Timestamp >= fromDate.Value);
            if (toDate.HasValue)
                query = query.Where(l => l.Timestamp <= toDate.Value);

            var entries = await query.OrderByDescending(l => l.Timestamp).ToListAsync();

            var viewModel = new LogsViewModel
            {
                LogEntries = entries,
                LevelFilter = levelFilter,
                TagFilter = tagFilter,
                FromDate = fromDate,
                ToDate = toDate,
                // Получаем уникальные уровни для выпадающего списка
                LevelOptions = new SelectList(await _context.LogEntries.Select(l => l.Level).Distinct().ToListAsync())
            };

            return View(viewModel);
        }
    }
}
