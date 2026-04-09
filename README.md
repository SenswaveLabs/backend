<div align="center">
  
  <h1> Sneswave Api </h1>
  <p> I am watching u... 😎 </p>

</div>

<br/>

## Status

![Build](https://github.com/SenswaveLabs/Backend/actions/workflows/dev-tests.yaml/badge.svg)
![Latest Release](https://img.shields.io/github/v/release/SenswaveLabs/Backend?label=version)

## Build With

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white&style=flat)
![.NET Web API](https://img.shields.io/badge/.NET_Web_API-0089D6?style=for-the-badge&logo=dotnet&logoColor=white&style=flat)
![.NET 8](https://img.shields.io/badge/.NET_8-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white&style=flat)
![Entity Framework](https://img.shields.io/badge/Entity_Framework-0089D6?style=for-the-badge&logo=dotnet&logoColor=white&style=flat)
![SignalR](https://img.shields.io/badge/SignalR-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white&style=flat)

## Idea

Project idea is to create Smart Home Iot platform for custom DIY devices. User creates his virtual home split it by rooms adds devices and defines their functions with operations and visualizes this functions using configuratble dashboards and widgets. Home can be shared with other users which can manage it similarry to owner or just use existing shared devices. Each home has data source that allows data streaming from and to system.

### Usage Example 1 - Change Lamp Mode

I have craeted custom Raspberry Pi Pico based LED controller. My controller supports 4 modes of working white light, color, rgb and loading. I want to easilly switch mode of my controller to adjust it with my mood. Also I want to reduce light power of my lamp beacause it is very bright at night. 

### Usage Example 2 - Turn off light when room is empty

Frquently when I am leaving my room i forget to switch off all lights. So each time I leave room I want lights to switch off autoamtically to save energy. 

### Usage Example 3 - Persistent MQTT Connection and Automations

Everytime I open my application I have to connect manually to MQTT server. I could keep app opened but it drains my phone battery. Also I want to be able to create automated actions when some conditions occur with configuration that does not rquire strict coupling between devices embeded into code.

## Contributing

Anyone is welcomed to create Pull Request.
For contributing instructions on developing code see `AGENTS.md` file, where basig concepts are explained.
You can also contribute by creating a bug information using `Bug report` or propose feature using `Feature request` templates.

## License

Distributed under the **Apache License 2.0**. See `LICENSE` for more information.

