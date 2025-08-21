using System;
using System.Collections.Generic;

namespace Simulator
{
    public static class SampleDataGenerator
    {
        private static readonly string[] Symbols = new[] { "AAPL", "MSFT", "GOOG", "AMZN", "TSLA", "NFLX", "NVDA", "META", "INTC", "IBM" };
        public static IEnumerable<string> GenerateMessages(int count, int columns)
        {
            var rnd = new Random();
            for (int i = 0; i < count; i++)
            {
                var sendTime = DateTime.UtcNow.ToString("O");
                string bookType = rnd.Next(2) == 0 ? "Order" : "Trade";
                string op = i % 3 == 0 ? "insert" : (i % 3 == 1 ? "update" : "delete");
                int rowIndex = rnd.Next(0, 2000000);
                long messageId = i + 1;
                string id = $"{bookType}_{messageId}";
                string symbol = Symbols[rnd.Next(Symbols.Length)];
                string timestamp = sendTime;
                double buyValue = Math.Round(rnd.NextDouble() * 1000, 2);
                double sellValue = Math.Round(rnd.NextDouble() * 1000, 2);
                int units = rnd.Next(1, 1000);
                var data = new string[columns];
                data[0] = id;
                data[1] = symbol;
                data[2] = timestamp;
                data[3] = buyValue.ToString();
                data[4] = sellValue.ToString();
                data[5] = units.ToString();
                for (int c = 6; c < columns; c++)
                    data[c] = $"DataX{c - 5}";
                yield return string.Join(",", new[] { sendTime, bookType, op, rowIndex.ToString(), messageId.ToString() }.Concat(data));
            }
        }
    }
}
