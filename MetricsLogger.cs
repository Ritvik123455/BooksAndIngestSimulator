using System;
using System.IO;
using System.Text;
using System.Collections.Concurrent;
using System.Threading;

namespace BooksAndIngestSimulator
{
    public class MetricsLogger
    {
        private readonly string _logPath;
        private readonly ConcurrentQueue<string> _lines = new();
        private readonly System.Threading.Timer _flushTimer;
        private bool _headerWritten = false;
        public MetricsLogger(string logPath)
        {
            _logPath = logPath;
            _flushTimer = new System.Threading.Timer(_ => Flush(), null, 1000, 1000);
        }
        public void Log(string line)
        {
            _lines.Enqueue(line);
        }
        private void Flush()
        {
            if (_lines.IsEmpty) return;
            bool writeHeader = !_headerWritten && !File.Exists(_logPath);
            using var sw = new StreamWriter(_logPath, true, Encoding.UTF8);
            if (writeHeader)
            {
                sw.WriteLine("MessageId,SendTime,ApplyTime,EndToEndLatencyMs");
                sw.WriteLine("THROUGHPUT,Throughput,P50,P95,RenderStart,RenderEnd");
                _headerWritten = true;
            }
            while (_lines.TryDequeue(out var line))
                sw.WriteLine(line);
        }
    }
}
