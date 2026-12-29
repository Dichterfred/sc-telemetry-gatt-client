# Star Citizen Telemetry GATT Client

This App provides a service for sending packages of data via GATT 

## Environment
For this project you may need .Net11 SDK downloadable [here](https://dotnet.microsoft.com/en-us/download/dotnet/11.0) also make shure that the in-game telemetry is enabled via: OPTIONS -> Comms, FOIP, VR & Head Tracking -> Telemetry : Yes
For further information advise [here](https://developers.robertsspaceindustries.com/sc/sdk/5.0.0/telemetry/)

## Settings
All needed app settings are to be made in [appSettings.json](./appsettings.json) if not provided add an empty appsettings.json in the same base directory as the .exe use this scheme as a bleprint:
```json
{
    "Telemetry": {
        "Adress" : "172.0.0.1:2942", 
        "Passphrase": ""    
    },
    "Gatt" : {
        "ServiceUUID" : "",         // created with CMD or (https://www.uuidgenerator.net/)
        "CharacteristicsUUID" : "",
        "SendIntervall": 1000
    }
}
```


## Download
All releases can be downloaded [here](https://github.com/Dichterfred/sc-telemetry-gatt-client/releases) with additional info on changes and new features for every Release