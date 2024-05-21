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

### Running Containers

In all cases swager should be available at: ```http://localhost:8080/swagger/index.html```

Remember to create ```.env``` file for ```docker-compose```.

#### Windows

Run: ```docker compose up -d```

#### MacOS

Run: ```docker-compose -f docker-compose.mac.yml up -d```

#### Development

Run: ```docker compose up -d``` and stop Api container.
Then using Rider or VS run https launchsetting.

##### Certificates

If certificates are missing run ```dotnent dev-certs https -t``` to generate certificates for localhost.