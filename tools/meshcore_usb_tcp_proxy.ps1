param(
    [string]$Serial = "COM4",
    [int]$Baud = 115200,
    [string]$Listen = "127.0.0.1",
    [int]$Port = 4404,
    [string]$LogFile = ""
)

function Write-ProxyLog {
    param([string]$Message)
    $line = (Get-Date -Format "HH:mm:ss") + " " + $Message
    if ($LogFile) {
        Add-Content -LiteralPath $LogFile -Value $line
    } else {
        Write-Host $line
    }
}

$serialPort = New-Object System.IO.Ports.SerialPort $Serial, $Baud, "None", 8, "One"
$serialPort.ReadTimeout = 50
$serialPort.WriteTimeout = 1000
$serialPort.DtrEnable = $false
$serialPort.RtsEnable = $false
$serialPort.Open()
Write-ProxyLog "serial open $Serial @$Baud"

$listener = [System.Net.Sockets.TcpListener]::new([System.Net.IPAddress]::Parse($Listen), $Port)
$listener.Start()
Write-ProxyLog "listening on ${Listen}:$Port"

$bufferSerial = New-Object byte[] 1024
$bufferTcp = New-Object byte[] 1024

try {
    while ($true) {
        $client = $listener.AcceptTcpClient()
        $endpoint = $client.Client.RemoteEndPoint.ToString()
        Write-ProxyLog "client connected $endpoint"
        $stream = $client.GetStream()
        try {
            while ($client.Connected) {
                if ($stream.DataAvailable) {
                    $read = $stream.Read($bufferTcp, 0, $bufferTcp.Length)
                    if ($read -le 0) { break }
                    $serialPort.Write($bufferTcp, 0, $read)
                    Write-ProxyLog "tcp->serial $read bytes"
                }
                try {
                    $count = $serialPort.BytesToRead
                    if ($count -gt 0) {
                        if ($count -gt $bufferSerial.Length) { $count = $bufferSerial.Length }
                        $read = $serialPort.Read($bufferSerial, 0, $count)
                        if ($read -gt 0) {
                            $stream.Write($bufferSerial, 0, $read)
                            $stream.Flush()
                            Write-ProxyLog "serial->tcp $read bytes"
                        }
                    }
                } catch [System.TimeoutException] {
                }
                Start-Sleep -Milliseconds 10
            }
        } finally {
            try { $client.Close() } catch {}
            Write-ProxyLog "client disconnected"
        }
    }
} finally {
    try { $listener.Stop() } catch {}
    try { $serialPort.Close() } catch {}
}
