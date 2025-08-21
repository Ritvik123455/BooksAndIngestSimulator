using System;
using System.Collections.Concurrent;
using System.Threading;
using System.Threading.Tasks;

namespace BooksAndIngestSimulator
{
    public class IngestWorker
    {
        private readonly BlockingCollection<BookMessage> _queue = new(10000);
        private readonly Action<BookMessage[]> _onBatch;
        private readonly int _batchSize;
        private readonly int _refreshMs;
        private CancellationTokenSource _cts;
        public IngestWorker(Action<BookMessage[]> onBatch, int batchSize = 1000, int refreshMs = 33)
        {
            _onBatch = onBatch;
            _batchSize = batchSize;
            _refreshMs = refreshMs;
        }
        public void Start()
        {
            _cts = new CancellationTokenSource();
            Task.Run(() => WorkerLoop(_cts.Token));
        }
        public void Stop() => _cts?.Cancel();
        public void Enqueue(BookMessage msg) => _queue.Add(msg);
        private void WorkerLoop(CancellationToken token)
        {
            var batch = new List<BookMessage>(_batchSize);
            while (!token.IsCancellationRequested)
            {
                batch.Clear();
                var sw = System.Diagnostics.Stopwatch.StartNew();
                while (batch.Count < _batchSize && sw.ElapsedMilliseconds < _refreshMs)
                {
                    if (_queue.TryTake(out var msg, _refreshMs - (int)sw.ElapsedMilliseconds))
                        batch.Add(msg);
                }
                if (batch.Count > 0)
                    _onBatch(batch.ToArray());
            }
        }
    }

    public class BookMessage
    {
        public DateTime SendTimestamp { get; set; }
        public string BookType { get; set; } // "Order" or "Trade"
        public string Op { get; set; } // "insert", "update", "delete"
        public int RowIndex { get; set; }
        public object[] Data { get; set; }
        public long MessageId { get; set; }
    }
}
