using System;
using System.IO;
using System.Net.Sockets;
using System.Threading.Tasks;

namespace Simulator
{
    class Program
    {
        static async Task Main(string[] args)
        {
            string host = args.Length > 0 ? args[0] : "127.0.0.1";
            int port = args.Length > 1 ? int.Parse(args[1]) : 5555;
            int messageCount = args.Length > 2 ? int.Parse(args[2]) : 100000;
            int columns = 50;
            bool useSampleFile = args.Length > 3 && args[3].Equals("--file", StringComparison.OrdinalIgnoreCase);
            string sampleFilePath = args.Length > 4 ? args[4] : "Simulator/SampleDataset.csv";

            using var client = new TcpClient();
            await client.ConnectAsync(host, port);
            using var stream = client.GetStream();
            using var writer = new StreamWriter(stream);

            if (useSampleFile && File.Exists(sampleFilePath))
            {
                // Skip header if present
                bool firstLine = true;
                foreach (var line in File.ReadLines(sampleFilePath))
                {
                    if (firstLine && line.StartsWith("Order/Trade ID")) { firstLine = false; continue; }
                    await writer.WriteLineAsync($"2024-06-01T12:00:00Z,Order,insert,0,1,{line}");
                }
            }
            else
            {
                foreach (var line in SampleDataGenerator.GenerateMessages(messageCount, columns))
                {
                    await writer.WriteLineAsync(line);
                }
            }
            await writer.FlushAsync();
            Console.WriteLine("Usage: Simulator.exe [host] [port] [messageCount] [--file path-to-csv]");
            Console.WriteLine("Example: Simulator.exe 192.168.1.1 5555 100");
            Console.WriteLine("Example: Simulator.exe 192.168.1.1 5555 100 --file SampleDataset.csv");
            Console.WriteLine("Done sending data. Press Enter to exit.");
            Console.ReadLine();
        }
    }
}