# Simulator

## Purpose
Sends high-volume OrderBook/TradeBook messages to the BooksAndIngestSimulator WinForms app over TCP for testing and benchmarking.

## Requirements
- Windows 10/11
- No .NET installation required (self-contained EXE)
- BooksAndIngestSimulator WinForms app (EXE)

## Usage

### 1. Start the WinForms App
- Double-click `BooksAndIngestSimulator.exe` to start the server on your PC.
- The app listens for TCP connections on port **5555** by default.

### 2. Run the Simulator
- Open a Command Prompt in the folder containing `Simulator.exe`.

#### Option 1: Send Randomly Generated Data
```
Simulator.exe [host] [port] [messageCount]
```
- `host`: Target IP (use `127.0.0.1` for local, or your PC's IPv4 for remote)
- `port`: Target port (default: 5555)
- `messageCount`: Number of messages to send (default: 100000)

**Example (local):**
```
Simulator.exe 127.0.0.1 5555 100
```
**Example (remote):**
```
Simulator.exe 192.168.1.10 5555 100
```

#### Option 2: Send Data from a Sample CSV File
```
Simulator.exe [host] [port] [messageCount] --file [path-to-csv]
```
- `--file`: Use this flag to send data from a CSV file instead of random data.
- `[path-to-csv]`: Path to your sample CSV file (default: Simulator/SampleDataset.csv)

**Example:**
```
Simulator.exe 127.0.0.1 5555 100 --file Simulator/SampleDataset.csv
```

## Sample Data
- Random messages are generated with 50 columns, randomized content, and CSV format:
  - `SendTimestamp,BookType,Op,RowIndex,MessageId,Data0,Data1,...,Data49`
- You can also use your own CSV file. See `Simulator/SampleDataset.csv` for the expected format.

## Output
- The WinForms app will ingest and display the data for visualization and filtering.
- Metrics are logged to `metrics_log.csv` in the app's folder.

## Troubleshooting
- If Simulator.exe closes instantly, run it from Command Prompt to see output.
- If you get connection errors, ensure the WinForms app is running and your firewall allows TCP port 5555.
- Use your PC's **IPv4 address** for remote connections.

## Contact
For support, contact the project maintainer.
