
/*
Demo Payload:
    Byte	Inhalt	                    Beispiel
    0-1	Kennung „SC“	                53 43
    2	Version	                        02
    3	Zähler, bei jedem Paket +1	    00
    4	Hunger in %	                    34 (52)
    5	Durst in %	                    33 (51)
    6	Gesundheit in %	                5C (92)
    7	Herzfrequenz in bpm	            3D (61)
    8	Textart: 1 = Name, 2 = Location	02
    9	Teil-Index und Anzahl der Teile	01 (Teil 1 von 1)
    10	Text-ID, bei neuem Text ändern	01
    11-26	Text in UTF-8, max. 16 Byte	Levski
*/

using System.ComponentModel;
using System.Runtime.InteropServices.WindowsRuntime;
using Microsoft.Extensions.Configuration;
using Payload;
using Windows.Devices.Bluetooth;
using Windows.Devices.Bluetooth.GenericAttributeProfile;
using Windows.Storage.Streams;

var settings = new ConfigurationBuilder()
    .SetBasePath(AppContext.BaseDirectory)
    .AddJsonFile("appsettings.json", optional: false)
    .AddEnvironmentVariables()
    .Build()
    .Get<AppSettings>() ?? new AppSettings();

if (checkSettings(settings)) return;


//var serviceUUID = new Guid("c3ca0231-dff3-4108-a650-ddfc4adf62e9");
var serviceUUID = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa");
//var characteristicsUUID = new Guid("5f9c88ba-b5d6-402e-b8bb-2afd0e32030a");
var characteristicsUUID = new Guid("aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaab");

int textType = 1;

var parameters = new GattLocalCharacteristicParameters
{
    CharacteristicProperties = GattCharacteristicProperties.Notify
};

var gattService = await GattServiceProvider.CreateAsync(serviceUUID);

var error = gattService.Error;
Console.WriteLine(error);

if (gattService.Error != BluetoothError.Success)
{
    throw new Exception("Service could not be established");
}

var serviceProvider = gattService.ServiceProvider;

var charResult = await serviceProvider.Service.CreateCharacteristicAsync(characteristicsUUID, parameters);

if (charResult.Error != BluetoothError.Success)
{
    throw new Exception("char Result Error");
}

var charResChar = charResult.Characteristic;

var advParameters = new GattServiceProviderAdvertisingParameters
{
    IsConnectable = true,
    IsDiscoverable = true,      
};




charResChar.SubscribedClientsChanged += (sender, args) =>
{
    var number = sender.SubscribedClients.Count;
    Console.WriteLine(number);
};

serviceProvider.StartAdvertising(advParameters);

Console.WriteLine("Warte auf die Uhr. Taste drücken zum Beenden.");

TelemetryGrabber telemetryGrabber = new TelemetryGrabber();


while (!Console.KeyAvailable)
{

    var payload = await getTelemetry(telemetryGrabber);


    IBuffer buffer = payload.AsBuffer();
    
    await charResChar.NotifyValueAsync(buffer);

    await Task.Delay(TimeSpan.FromSeconds(0.2));
}


serviceProvider.StopAdvertising();


async Task<byte[]> getTelemetry(TelemetryGrabber grabber)
{
    var frame = await grabber.main();
    if (frame.Game.State != "GAME_STATE_IN_GAME") return [0x00];
    
    var Vitals = frame.Actor.Vitals;
    Packet payload = new Packet();

    
    if (textType == 1)
    {
        payload.setValues(
            (int)Math.Floor(Vitals.Hunger.Current),
            (int)Math.Floor(Vitals.Thirst.Current),
            (int)Math.Floor(Vitals.Health.Current),
            (int)Math.Floor(Vitals.HeartRate),
            0x01,
            01,
            frame.Actor.State.PlayerName
        );
        textType ++;
    } else
    {
        payload.setValues(
            (int)Math.Floor(Vitals.Hunger.Current),
            (int)Math.Floor(Vitals.Thirst.Current),
            (int)Math.Floor(Vitals.Health.Current),
            (int)Math.Floor(Vitals.HeartRate),
            textType,
            0x02,
            frame.Actor.State.Location.Hierarchy[0].DisplayName
        );
        textType --;
    }

    
    
    return payload.getPayloadAsBytes();
}



bool checkSettings(AppSettings settings)
{
    if (string.IsNullOrWhiteSpace(settings.Telemetry.Passphrase))
{
    Console.WriteLine("Bitte Passphrase in appsettings.json eintragen");
    return true;
}

if (string.IsNullOrWhiteSpace(settings.Ble.ServiceUUID))
{
    Console.WriteLine("Bitte eine gültige ServiceUUID eintragen");
    return true;
}

if (string.IsNullOrWhiteSpace(settings.Ble.characteristicsUUID))
{
    Console.WriteLine("Bitte eine gültige CharacteristicsUUID eintragen");
    return true;
}

return false;
}