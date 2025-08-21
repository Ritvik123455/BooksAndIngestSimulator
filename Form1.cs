using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace BooksAndIngestSimulator
{
    public partial class Form1 : Form
    {
        private const int BookColumns = 50;
        private const int MaxRows = 2_000_000;
        private OrderBookStore orderBookStore;
        private TradeBookStore tradeBookStore;
        private IngestWorker ingestWorker;
        private MetricsLogger metricsLogger;
        private TcpIngestReceiver tcpReceiver;
        private System.Windows.Forms.Timer uiRefreshTimer;
        private int uiRefreshMs = 33;
        private int batchSize = 1000;
        private List<double> latencies = new();
        private int messagesApplied = 0;
        private DateTime lastThroughputReport = DateTime.UtcNow;
        private int messagesSinceLastReport = 0;
        private System.Windows.Forms.Timer metricsReportTimer;
        private DateTime renderStart;
        private DateTime renderEnd;
        private string orderBookIdFilter = string.Empty;
        private string orderBookSymbolFilter = string.Empty;
        private string tradeBookIdFilter = string.Empty;
        private string tradeBookSymbolFilter = string.Empty;
        private CancellationTokenSource filterCts;

        public Form1()
        {
            InitializeComponent();
            // Enable double buffering to reduce flicker in DataGridView
            typeof(System.Windows.Forms.DataGridView).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.SetValue(orderBookGrid, true, null);
            typeof(System.Windows.Forms.DataGridView).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)?.SetValue(tradeBookGrid, true, null);
            orderBookStore = new OrderBookStore(BookColumns);
            tradeBookStore = new TradeBookStore(BookColumns);
            InitGrids();
            metricsLogger = new MetricsLogger("metrics_log.csv");
            ingestWorker = new IngestWorker(OnBatch, batchSize, uiRefreshMs);
            tcpReceiver = new TcpIngestReceiver(5555, ingestWorker, metricsLogger);
            tcpReceiver.Start();
            ingestWorker.Start();
            uiRefreshTimer = new System.Windows.Forms.Timer();
            uiRefreshTimer.Interval = uiRefreshMs;
            uiRefreshTimer.Tick += (s, e) => RefreshGrids();
            uiRefreshTimer.Start();
            metricsReportTimer = new System.Windows.Forms.Timer();
            metricsReportTimer.Interval = 1000; // 1 second
            metricsReportTimer.Tick += (s, e) => ReportMetrics();
            metricsReportTimer.Start();
            // Ensure orderBookIdFilterTextBox and orderBookSymbolFilterTextBox are initialized
            if (orderBookIdFilterTextBox != null)
                orderBookIdFilterTextBox.TextChanged += (s, e) => StartFilterTask();
            if (orderBookSymbolFilterTextBox != null)
                orderBookSymbolFilterTextBox.TextChanged += (s, e) => StartFilterTask();
            tradeBookIdFilterTextBox.TextChanged += (s, e) => StartFilterTask();
            tradeBookSymbolFilterTextBox.TextChanged += (s, e) => StartFilterTask();
        }

        private void InitGrids()
        {
            string[] headers = new string[BookColumns];
            headers[0] = "Order/Trade ID";
            headers[1] = "Symbol";
            headers[2] = "Timestamp";
            headers[3] = "Buy Value";
            headers[4] = "Sell Value";
            headers[5] = "Units";
            for (int i = 6; i < BookColumns; i++)
                headers[i] = $"DataX{i - 5}";
            orderBookGrid.ColumnCount = BookColumns;
            tradeBookGrid.ColumnCount = BookColumns;
            for (int i = 0; i < BookColumns; i++)
            {
                orderBookGrid.Columns[i].HeaderText = headers[i];
                tradeBookGrid.Columns[i].HeaderText = headers[i];
            }
            orderBookGrid.RowCount = Math.Max(1, orderBookStore.RowCount);
            tradeBookGrid.RowCount = Math.Max(1, tradeBookStore.RowCount);
            orderBookGrid.CellValueNeeded += OrderBookGrid_CellValueNeeded;
            tradeBookGrid.CellValueNeeded += TradeBookGrid_CellValueNeeded;
        }

        private void StartFilterTask()
        {
            filterCts?.Cancel();
            filterCts = new CancellationTokenSource();
            var token = filterCts.Token;
            orderBookIdFilter = orderBookIdFilterTextBox.Text.Trim();
            orderBookSymbolFilter = orderBookSymbolFilterTextBox.Text.Trim();
            tradeBookIdFilter = tradeBookIdFilterTextBox.Text.Trim();
            tradeBookSymbolFilter = tradeBookSymbolFilterTextBox.Text.Trim();
            Task.Run(() => ApplyFiltersAsync(token));
        }

        private async Task ApplyFiltersAsync(CancellationToken token)
        {
            // Debounce: wait 200ms before filtering
            await Task.Delay(200, token);
            if (token.IsCancellationRequested) return;
            // Run filtering logic on a background thread, then update UI
            var orderFilteredRows = await Task.Run(() => orderBookStoreRowsFiltered(), token);
            var tradeFilteredRows = await Task.Run(() => tradeBookStoreRowsFiltered(), token);
            if (token.IsCancellationRequested) return;
            Invoke(new Action(() => {
                renderStart = DateTime.UtcNow;
                if (!string.IsNullOrEmpty(orderBookIdFilter) || !string.IsNullOrEmpty(orderBookSymbolFilter))
                    orderBookGrid.RowCount = Math.Max(1, orderFilteredRows.Count);
                else
                    orderBookGrid.RowCount = Math.Max(1, orderBookStore.RowCount);
                if (!string.IsNullOrEmpty(tradeBookIdFilter) || !string.IsNullOrEmpty(tradeBookSymbolFilter))
                    tradeBookGrid.RowCount = Math.Max(1, tradeFilteredRows.Count);
                else
                    tradeBookGrid.RowCount = Math.Max(1, tradeBookStore.RowCount);
                orderBookGrid.Invalidate();
                tradeBookGrid.Invalidate();
                renderEnd = DateTime.UtcNow;
            }));
        }

        private void OrderBookGrid_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (!string.IsNullOrEmpty(orderBookIdFilter) || !string.IsNullOrEmpty(orderBookSymbolFilter))
            {
                var filteredRows = orderBookStoreRowsFiltered();
                if (e.RowIndex < filteredRows.Count)
                    e.Value = filteredRows[e.RowIndex][e.ColumnIndex];
                else
                    e.Value = null;
            }
            else
            {
                e.Value = orderBookStore.GetValue(e.RowIndex, e.ColumnIndex);
            }
        }

        private void TradeBookGrid_CellValueNeeded(object sender, DataGridViewCellValueEventArgs e)
        {
            if (!string.IsNullOrEmpty(tradeBookIdFilter) || !string.IsNullOrEmpty(tradeBookSymbolFilter))
            {
                var filteredRows = tradeBookStoreRowsFiltered();
                if (e.RowIndex < filteredRows.Count)
                    e.Value = filteredRows[e.RowIndex][e.ColumnIndex];
                else
                    e.Value = null;
            }
            else
            {
                e.Value = tradeBookStore.GetValue(e.RowIndex, e.ColumnIndex);
            }
        }

        private List<object[]> orderBookStoreRowsFiltered()
        {
            var result = new List<object[]>();
            for (int i = 0; i < orderBookStore.RowCount; i++)
            {
                var id = orderBookStore.GetValue(i, 0) as string;
                var symbol = orderBookStore.GetValue(i, 1) as string;
                bool idMatch = string.IsNullOrEmpty(orderBookIdFilter) || (id != null && id.Contains(orderBookIdFilter, StringComparison.OrdinalIgnoreCase));
                bool symbolMatch = string.IsNullOrEmpty(orderBookSymbolFilter) || (symbol != null && symbol.Contains(orderBookSymbolFilter, StringComparison.OrdinalIgnoreCase));
                if (idMatch && symbolMatch)
                {
                    var rowData = new object[BookColumns];
                    for (int c = 0; c < BookColumns; c++)
                        rowData[c] = orderBookStore.GetValue(i, c);
                    result.Add(rowData);
                }
            }
            return result;
        }

        private List<object[]> tradeBookStoreRowsFiltered()
        {
            var result = new List<object[]>();
            for (int i = 0; i < tradeBookStore.RowCount; i++)
            {
                var id = tradeBookStore.GetValue(i, 0) as string;
                var symbol = tradeBookStore.GetValue(i, 1) as string;
                bool idMatch = string.IsNullOrEmpty(tradeBookIdFilter) || (id != null && id.Contains(tradeBookIdFilter, StringComparison.OrdinalIgnoreCase));
                bool symbolMatch = string.IsNullOrEmpty(tradeBookSymbolFilter) || (symbol != null && symbol.Contains(tradeBookSymbolFilter, StringComparison.OrdinalIgnoreCase));
                if (idMatch && symbolMatch)
                {
                    var rowData = new object[BookColumns];
                    for (int c = 0; c < BookColumns; c++)
                        rowData[c] = tradeBookStore.GetValue(i, c);
                    result.Add(rowData);
                }
            }
            return result;
        }

        private void OnBatch(BookMessage[] batch)
        {
            foreach (var msg in batch)
            {
                DateTime applyTime = DateTime.UtcNow;
                if (msg.BookType == "Order")
                {
                    if (msg.Op == "insert") orderBookStore.AddRow(msg.Data);
                    else if (msg.Op == "update") orderBookStore.UpdateRow(msg.RowIndex, msg.Data);
                    else if (msg.Op == "delete") orderBookStore.RemoveRow(msg.RowIndex);
                }
                else if (msg.BookType == "Trade")
                {
                    if (msg.Op == "insert") tradeBookStore.AddRow(msg.Data);
                    else if (msg.Op == "update") tradeBookStore.UpdateRow(msg.RowIndex, msg.Data);
                    else if (msg.Op == "delete") tradeBookStore.RemoveRow(msg.RowIndex);
                }
                // Compute end-to-end latency
                double latencyMs = (applyTime - msg.SendTimestamp).TotalMilliseconds;
                latencies.Add(latencyMs);
                messagesApplied++;
                messagesSinceLastReport++;
                metricsLogger.Log($"{msg.MessageId},{msg.SendTimestamp:O},{applyTime:O},{latencyMs:F2}");
            }
        }

        private void RefreshGrids()
        {
            renderStart = DateTime.UtcNow;
            if (!string.IsNullOrEmpty(orderBookIdFilter) || !string.IsNullOrEmpty(orderBookSymbolFilter))
                orderBookGrid.RowCount = Math.Max(1, orderBookStoreRowsFiltered().Count);
            else
                orderBookGrid.RowCount = Math.Max(1, orderBookStore.RowCount);
            if (!string.IsNullOrEmpty(tradeBookIdFilter) || !string.IsNullOrEmpty(tradeBookSymbolFilter))
                tradeBookGrid.RowCount = Math.Max(1, tradeBookStoreRowsFiltered().Count);
            else
                tradeBookGrid.RowCount = Math.Max(1, tradeBookStore.RowCount);
            orderBookGrid.Invalidate();
            tradeBookGrid.Invalidate();
            renderEnd = DateTime.UtcNow;
        }

        private void ReportMetrics()
        {
            if (latencies.Count == 0) return;
            double throughput = messagesSinceLastReport / (DateTime.UtcNow - lastThroughputReport).TotalSeconds;
            lastThroughputReport = DateTime.UtcNow;
            messagesSinceLastReport = 0;
            var sorted = latencies.OrderBy(x => x).ToList();
            double p50 = sorted[(int)(sorted.Count * 0.5)];
            double p95 = sorted[(int)(sorted.Count * 0.95)];
            metricsLogger.Log($"THROUGHPUT,{throughput:F2},P50,{p50:F2},P95,{p95:F2},RenderStart,{renderStart:O},RenderEnd,{renderEnd:O}");
            latencies.Clear();
        }
    }
}
