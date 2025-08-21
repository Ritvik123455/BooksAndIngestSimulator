using System;
using System.Net;
using System.Net.Sockets;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BooksAndIngestSimulator
{
    public class TcpIngestReceiver
    {
        private readonly int _port;
        private readonly IngestWorker _worker;
        private readonly MetricsLogger _logger;
        private TcpListener _listener;
        public TcpIngestReceiver(int port, IngestWorker worker, MetricsLogger logger)
        {
            _port = port;
            _worker = worker;
            _logger = logger;
        }
        public void Start()
        {
            _listener = new TcpListener(IPAddress.Any, _port);
            _listener.Start();
            Task.Run(() => AcceptLoop());
        }
        private async Task AcceptLoop()
        {
            while (true)
            {
                var client = await _listener.AcceptTcpClientAsync();
                _ = Task.Run(() => HandleClient(client));
            }
        }
        private void HandleClient(TcpClient client)
        {
            using var stream = client.GetStream();
            using var reader = new StreamReader(stream, Encoding.UTF8);
            string line;
            while ((line = reader.ReadLine()) != null)
            {
                var timings = new MessageTimings { ReceiveTime = DateTime.UtcNow };
                var msg = ParseCsv(line, timings);
                timings.QueueTime = DateTime.UtcNow;
                _worker.Enqueue(msg);
                _logger.Log($"{msg.MessageId},{timings.SendTime:O},{timings.ReceiveTime:O},{timings.QueueTime:O}");
            }
        }
        private BookMessage ParseCsv(string line, MessageTimings timings)
        {
            var parts = line.Split(',');
            timings.SendTime = DateTime.Parse(parts[0]);
            var data = parts.Length > 5 ? parts[5..] : Array.Empty<string>();
            // Ensure data is always length 50
            if (data.Length < 50)
                data = data.Concat(Enumerable.Repeat(string.Empty, 50 - data.Length)).ToArray();
            else if (data.Length > 50)
                data = data.Take(50).ToArray();
            return new BookMessage
            {
                SendTimestamp = timings.SendTime,
                BookType = parts[1],
                Op = parts[2],
                RowIndex = int.Parse(parts[3]),
                MessageId = long.Parse(parts[4]),
                Data = data
            };
        }
        private class MessageTimings
        {
            public DateTime SendTime;
            public DateTime ReceiveTime;
            public DateTime QueueTime;
        }
    }
}
