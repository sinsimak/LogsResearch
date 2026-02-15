using LogsResearch.Model;

namespace LogsResearch.Parser
{
    public interface ILogParser
    {
        bool TryParse(string line, out LogEntry entry);
    }
}
