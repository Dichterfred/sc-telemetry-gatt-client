using Grpc.Core;
using Grpc.Net.Client;
using Sc.Game.Telemetry.V1;
using System.Text.Json;
using System.Text.Json.Serialization;


class TelemetryGrabber
{
    public async Task<TelemetryFrame> main(AppSettings settings) {
        Environment.SetEnvironmentVariable("SC_PASSPHRASE", settings.Telemetry.Passphrase, EnvironmentVariableTarget.User);
    string passphrase = Environment.GetEnvironmentVariable("SC_PASSPHRASE", EnvironmentVariableTarget.User) 
        ?? throw new InvalidOperationException("No passphrase set");

    var channel = GrpcChannel.ForAddress(settings.Telemetry.Address);
    var client = new GameTelemetryService.GameTelemetryServiceClient(channel);

    Metadata auth = new Metadata
    {
        { "authorization", "Bearer " + passphrase }
    };

    var req = new TelemetryStreamRequest();
    var call = client.TelemetryStream(req, auth);

    try
    {
        await call.ResponseStream.MoveNext();
    }
    catch (RpcException)
    {
        Console.WriteLine("Star Citizen is not reachable or not running");
        return null;
    }
    
    Console.WriteLine(call.ResponseStream.Current);

    var options = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    TelemetryFrame frame = JsonSerializer.Deserialize<TelemetryFrame>(call.ResponseStream.Current.ToString(), options)
        ?? throw new InvalidOperationException("Failed to deserialize telemetry frame.");

    
    return frame;
}


public record TelemetryFrame(
    [property: JsonPropertyName("header")] Header Header,
    [property: JsonPropertyName("actor")] Actor Actor,
    [property: JsonPropertyName("game")] Game Game);

public record Header(
    long Sequence,
    long GameTimeUnixMs);

public record Actor(
    Vitals Vitals,
    ActorState State,
    ActorEnvironment Environment);

public record Vitals(
    Stat Health,
    Stat Oxygen,
    Stat Hunger,
    Stat Thirst,
    Stat BodyTemperature,
    double HeartRate,
    double Gravity,
    double Pressure);

public record Stat(double Current, double Max);

public record ActorState(
    string Locomotion,
    long UecBalance,
    Location Location,
    string PlayerName);

public record Location(
    List<LocationNode> Hierarchy,
    Jurisdiction Jurisdiction);

public record LocationNode(string Id, string DisplayName);

public record Jurisdiction(string Id, string DisplayName);

public record ActorEnvironment(
    double ExternalTemperature,
    bool BreathableAtmosphere);

public record Game(
    string State,
    string GameMode,
    DebugInfo Debug);

public record DebugInfo(
    double Fps,
    double FrameTimeMs,
    double MainThreadMs,
    double RenderThreadMs,
    double GpuMs,
    Vram Vram,
    NetworkInfo Network,
    ServerInfo Server,
    long UniverseTimeUnixMs,
    string ShardId);

public record Vram(int UsedMb, int BudgetMb);

public record NetworkInfo(
    double PingMs,
    long BitsPerSecondIn,
    long BitsPerSecondOut);

public record ServerInfo(
    double Fps,
    double MinFrameTimeMs,
    double MaxFrameTimeMs);
}

