<div align="center">
  
  <h1> Sneswave Api </h1>
  <p> I am watching u... 😎 </p>

  <div>
    <a href="https://github.com/Deve-Lite/Senswave-Api/network/members">
      <img src="https://img.shields.io/github/forks/Deve-Lite/Senswave-Api" alt="forks" />
    </a>
    <a href="https://github.com/Deve-Lite/Senswave-Api/stargazers">
      <img src="https://img.shields.io/github/stars/Deve-Lite/Senswave-Api" alt="stars" />
    </a>
    <a href="https://github.com/Deve-Lite/Senswave-Api/issues/">
      <img src="https://img.shields.io/github/issues/Deve-Lite/Senswave-Api" alt="open issues" />
    </a>
    <a href="https://github.com/Deve-Lite/Senswave-Api/blob/master/LICENSE">
      <img src="https://img.shields.io/github/license/Deve-Lite/Senswave-Api" alt="license" />
    </a>
    <a href="https://github.com/Deve-Lite/Senswave-Api/actions/workflows/BuildDotnet.yml">
      <img src="https://github.com/Deve-Lite/Senswave-Api/actions/workflows/BuildDotnet.yml/badge.svg" alt="dotnet" />
    </a>
    <a href="https://github.com/Deve-Lite/Senswave-Api/actions/workflows/BuildDocker.yml">
      <img src="https://github.com/Deve-Lite/Senswave-Api/actions/workflows/BuildDocker.yml/badge.svg" alt="docker" />
    </a>
  </div>
</div>

<br/>

### Build With

![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white&style=flat)
![.NET Web API](https://img.shields.io/badge/.NET_Web_API-0089D6?style=for-the-badge&logo=dotnet&logoColor=white&style=flat)
![.NET 8](https://img.shields.io/badge/.NET_8-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white&style=flat)
![Entity Framework](https://img.shields.io/badge/Entity_Framework-0089D6?style=for-the-badge&logo=dotnet&logoColor=white&style=flat)
![SignalR](https://img.shields.io/badge/SignalR-5C2D91?style=for-the-badge&logo=dotnet&logoColor=white&style=flat)

### Projct Idea

Solution is part of Senswave application.
More Description will be added.

Organized with clarity in mind, the solution is neatly divided into two primary folders: ```test``` and ```src```.

### Develoopment Environment

#### Docker Compose

- Create ```.env``` file.
- Copy contents of ```.env.template``` to ```.env``` 
- Run: ```docker compose up -d```

#### Visual Studio

Run docker compose and remove api ale should be working fine.
Also you can set separetly required contianers and provide valid configuration.

##### Certificates

If certificates are missing for visual stuido https run ```dotnent dev-certs https -t``` to generate certificates for localhost.

##### Local Secrets

Secrets can be used for things like Google secrets, passwords...

To initialize them run ` dotnet user-secrets init` in Nuget Manager Console in Visual Studio.
To add env run (list of current secrets):
- `dotnet user-secrets set "Modules:Users:Auth:Google:ClientSecret" ""`
- `dotnet user-secrets set "Modules:Users:Auth:Google:ClientId" ""`

#### Ngrok

Ngrok allows to host local host port (api) to the internet so that allows to test on real device.

- Run Docker Compose
- Create ngrok account
- install ngrok ```brew install ngrok/ngrok/ngrok```
- add ngrok token ``` ngrok config add-authtoken ... ```
- run ``` ngrok http http://localhost:portapki ```

This will generate random https app domain.
Optionally you can create static domain and change last command to include static domain.

#### Code Coverage

- `dotnet-coverage collect "dotnet test" -f cobertura -o coverage.cobertura.xml`
- `reportgenerator -reports:coverage.cobertura.xml -targetdir:coverage-report -reporttypes:Html`


### Swagger

If ```ASPNETCORE_ENVIRONMENT=Development```, swager should be available at: ```http://localhost:{provided port most liekly 8080 or 8090}/swagger/index.html```

### Development Rules

This section will present basic development rules and conventions

#### Endpoints Commands and Queries Conventions

Naming endpoints, features and elements

- Endpoints displaying list is combination of 2 get endpoints (if needed)
  - GET ```{base}/{entity}/display``` or ```{base}/{entity}/display?{dependency}``` if data is queried upon dependency
    - Folders and connected classes should be named DisplaySomethings
  - GET ```{base}/{entity}/{id}/display``` - if collection elements need to be refreshed
    - Folders and connected classes should be named DisplaySomething

- Endpoint displaying entity for normal page where user cna make editions:
  - GET ```{base}/{entity}/{id}```
    - Folders and connected classes should be named GetSomething

- Other endopints
  - POST ```{base}/{entity}```
    - Folders and connected classes should be named CreateSomething
  - PATCH ```{base}/{entity}/{id}```
    - Folders and connected classes should be named UpdateSomething
  - PUT ```{base}/{entity}/{id}/{dependencyname}```
    - Folders and connected classes should be descriptive simillaryt to displaysomethings like enableautomation
  - DELETE ```{base}/{entity}/{id}```
    - Folders and connected classes should be named DeleteSomething

#### Api

- don't use `Dto` for incoming or outcoming request objects here use `{Something}Request` or `{Something}Response` instead
- use `Dto` for Models inside of Response like element is returing list of `Dto` objects after mapping
- always return object with lists if applicative
- don't share single `Dto`, `Request`, `Response` classes between 2 Features - sperataion of concerns

- always create Extensions for commands ex. `ToDeleteCommand`, `ToCreateCommand`
- always create Extensions for `ToResponse` if applicative
- don't create Exensionf for `ToQuery`

#### Application

- name handlers just `{Something}Handlers` instead of `{Something}CommandHandler`
- everything split by features except repositoreis

#### Domain 

- in repositories definition use `List<T>` instead ofinterfaces
- Enums should always have 2 properites `Invalid` and `Empty` for improved validation in application module
- Enums must have extensions methods changing strings and enum in both directions

#### Infrastructure

- everything split by features except repositoreis
- todo enhancments for lists


