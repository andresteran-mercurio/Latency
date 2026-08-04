using System.Diagnostics;
using System.Globalization;
using System.Net;
using System.Net.Sockets;
using System.Text;

Console.OutputEncoding = Encoding.UTF8;

// El servidor usa un puerto libre de la máquina local.
var listener = new TcpListener(IPAddress.Loopback, 0);
listener.Start();
int port = ((IPEndPoint)listener.LocalEndpoint).Port;
Task serverTask = Task.Run(() => RunServer(listener));

try
{
    using var client = new TcpClient { NoDelay = true };
    client.Connect(IPAddress.Loopback, port);

    using NetworkStream stream = client.GetStream();
    using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
    using var writer = new StreamWriter(stream, new UTF8Encoding(false), leaveOpen: true)
    {
        AutoFlush = true
    };

    // Este intercambio no se mide; evita que el arranque afecte la primera prueba.
    writer.WriteLine("CALENTAMIENTO");
    _ = reader.ReadLine();

    string logPath = Path.Combine(Directory.GetCurrentDirectory(), "logs", "latency.log");
    Directory.CreateDirectory(Path.GetDirectoryName(logPath)!);

    Console.WriteLine("APLICACIÓN TCP - TIEMPO DE RESPUESTA");
    Console.WriteLine("Escriba algo y presione Enter. Escriba 'salir' para terminar.");
    Console.WriteLine();

    while (true)
    {
        Console.Write("Usted: ");
        string? message = Console.ReadLine();

        if (message is null || message.Equals("salir", StringComparison.OrdinalIgnoreCase))
        {
            break;
        }

        if (string.IsNullOrWhiteSpace(message))
        {
            continue;
        }

        long start = Stopwatch.GetTimestamp();
        writer.WriteLine(message);
        string response = reader.ReadLine() ?? throw new IOException("El servidor no respondió.");
        TimeSpan elapsed = Stopwatch.GetElapsedTime(start);

        Console.WriteLine($"Servidor: {response}");
        Console.WriteLine($"Tiempo: {elapsed.TotalMilliseconds:F6} ms " +
                          $"({elapsed.TotalMilliseconds * 1_000:F3} µs)");
        Console.WriteLine(elapsed.TotalMilliseconds < 1
            ? "Menor a 1 ms: SÍ"
            : "Menor a 1 ms: NO");
        Console.WriteLine();

        SaveLog(logPath, message, response, elapsed);
    }
}
finally
{
    listener.Stop();
    await serverTask;
}

static void RunServer(TcpListener listener)
{
    try
    {
        using TcpClient client = listener.AcceptTcpClient();
        client.NoDelay = true;

        using NetworkStream stream = client.GetStream();
        using var reader = new StreamReader(stream, Encoding.UTF8, leaveOpen: true);
        using var writer = new StreamWriter(stream, new UTF8Encoding(false), leaveOpen: true)
        {
            AutoFlush = true
        };

        string? message;
        while ((message = reader.ReadLine()) is not null)
        {
            writer.WriteLine($"RESPUESTA: {message}");
        }
    }
    catch (SocketException)
    {
        // Finalización normal cuando se cierra la aplicación.
    }
}

static void SaveLog(string path, string message, string response, TimeSpan elapsed)
{
    string line = string.Join(" | ",
        DateTimeOffset.Now.ToString("O", CultureInfo.InvariantCulture),
        $"mensaje={message.Replace('|', '/')}",
        $"respuesta={response.Replace('|', '/')}",
        $"latencia_us={(elapsed.TotalMilliseconds * 1_000).ToString("F3", CultureInfo.InvariantCulture)}",
        $"latencia_ms={elapsed.TotalMilliseconds.ToString("F6", CultureInfo.InvariantCulture)}");

    File.AppendAllText(path, line + Environment.NewLine);
}
