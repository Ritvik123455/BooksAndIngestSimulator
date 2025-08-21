using System;
using System.Collections.Generic;

namespace BooksAndIngestSimulator
{
    public class OrderBookStore
    {
        private readonly int _columns;
        private readonly List<object[]> _rows = new();
        public OrderBookStore(int columns) { _columns = columns; }
        public int RowCount => _rows.Count;
        public void AddRow(object[] row) { _rows.Add(row); }
        public void UpdateRow(int index, object[] row) { if (index >= 0 && index < _rows.Count) _rows[index] = row; }
        public void RemoveRow(int index) { if (index >= 0 && index < _rows.Count) _rows.RemoveAt(index); }
        public object GetValue(int row, int col) { return (row >= 0 && row < _rows.Count && col >= 0 && col < _columns) ? _rows[row][col] : null; }
    }

    public class TradeBookStore
    {
        private readonly int _columns;
        private readonly List<object[]> _rows = new();
        public TradeBookStore(int columns) { _columns = columns; }
        public int RowCount => _rows.Count;
        public void AddRow(object[] row) { _rows.Add(row); }
        public void UpdateRow(int index, object[] row) { if (index >= 0 && index < _rows.Count) _rows[index] = row; }
        public void RemoveRow(int index) { if (index >= 0 && index < _rows.Count) _rows.RemoveAt(index); }
        public object GetValue(int row, int col) { return (row >= 0 && row < _rows.Count && col >= 0 && col < _columns) ? _rows[row][col] : null; }
    }
}
