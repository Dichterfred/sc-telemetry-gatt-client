public class AppSettings
{
    public TelemetrySettings Telemetry { get; set; } = new();
    public BleSettings Ble { get; set; } = new();
}

public class TelemetrySettings
{
    public string Address { get; set; } = "http://127.0.0.1:2942";
    public string Passphrase { get; set; } = "";
}

public class BleSettings
{
    public int SendIntervalMs { get; set; } = 1000;
    public string ServiceUUID {get; set;} = "";
    public string characteristicsUUID {get; set;} = "";


}