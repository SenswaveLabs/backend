<div align="center">

  <h1>Senswave Backend</h1>
  <p>The API and MQTT services behind your DIY smart home</p>

  <div>
    <a href="https://github.com/SenswaveLabs/backend/actions/workflows/ci.yaml">
      <img src="https://github.com/SenswaveLabs/backend/actions/workflows/ci.yaml/badge.svg?branch=main" alt="CI status" />
    </a>
    <a href="https://github.com/SenswaveLabs/backend/actions/workflows/images-main.yaml">
      <img src="https://github.com/SenswaveLabs/backend/actions/workflows/images-main.yaml/badge.svg?branch=main" alt="Images status" />
    </a>
    <a href="https://codecov.io/gh/SenswaveLabs/backend">
      <img src="https://codecov.io/gh/SenswaveLabs/backend/graph/badge.svg" alt="Coverage" />
    </a>
    <a href="https://github.com/SenswaveLabs/Backend">
      <img src="https://img.shields.io/github/stars/SenswaveLabs/Backend?style=flat" alt="stars" />
    </a>
    <a href="https://github.com/SenswaveLabs/Backend/forks">
      <img src="https://img.shields.io/github/forks/SenswaveLabs/Backend?style=flat" alt="forks" />
    </a>
    <a href="https://github.com/SenswaveLabs/Backend/issues">
      <img src="https://img.shields.io/github/issues/SenswaveLabs/Backend" alt="open issues" />
    </a>
  </div>
</div>

<br/>

### Built With

![.NET](https://img.shields.io/badge/.NET%2010-512BD4?logo=dotnet&logoColor=white&style=flat)
![Entity Framework Core](https://img.shields.io/badge/EF%20Core%2010-512BD4?logo=dotnet&logoColor=white&style=flat)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL%2017-4169E1?logo=postgresql&logoColor=white&style=flat)
![RabbitMQ](https://img.shields.io/badge/RabbitMQ%204-FF6600?logo=rabbitmq&logoColor=white&style=flat)
![MQTT](https://img.shields.io/badge/MQTT-660066?logo=mqtt&logoColor=white&style=flat)
![SignalR](https://img.shields.io/badge/SignalR-512BD4?logo=dotnet&logoColor=white&style=flat)

## About the project

Senswave is a smart home platform for people who build their own devices. This backend keeps
the connection to their MQTT brokers, stores what devices report and serves the
[mobile app](https://github.com/SenswaveLabs/Mobile).

- **Any MQTT device.** Users describe what a device can do with typed operations.
- **Always connected.** The backend receives data even when the app is closed.
- **Dashboards.** Operations become buttons, switches, sliders, charts and other widgets.
- **Automations.** Actions run when the conditions set by the user are met.
- **Shared homes.** Owners invite others and choose what they can view or manage.
- **Live updates.** Changes reach connected apps as they happen.

## Quick start

With Docker running:

```powershell
cd docker
Copy-Item .env.template .env      # macOS/Linux: cp .env.template .env
docker compose up -d --build
```

Then open <http://localhost:7070/api/version>. The [setup guide](docs/setup.md) covers test
accounts, running from source and common problems.

## Documentation

| I want to… | Go to |
|------------|-------|
| Install the tools and start the backend | [Setup guide](docs/setup.md) |
| Run unit, integration or end-to-end tests | [Setup guide: tests](docs/setup.md#5-run-the-tests) |
| Deploy to staging or production | [Setup guide: deployment](docs/setup.md#6-deploy) |
| Learn what the product does and its main concepts | [Product context](docs/agents/product.md) |
| Find my way around modules, data flow and the API | [Architecture and API](docs/agents/architecture.md) |
| Add an endpoint or change existing code | [Development rules](docs/agents/development.md) |
| Follow the steps from an idea to a review | [Development workflow](docs/agents/workflow.md) |
| Decide which tests to write | [Testing](docs/agents/testing.md) |
| Learn why something is built this way | [Decision records](docs/adr/README.md) |
| Change ports, HTTPS or other Docker settings | [Running Docker](docker/README.md) |
| See how data flows through the system | [Data flow diagram](docs/flows/DataFlow.drawio), opens in [draw.io](https://app.diagrams.net) |
| Work on the code with an AI agent | [AGENTS.md](AGENTS.md) |

## Contributing

Start with the [setup guide](docs/setup.md), then read the
[development rules](docs/agents/development.md). Pull request titles start with `feat:`, `fix:` or
`chore:`.

## License

Distributed under the Apache License 2.0. See [LICENSE](LICENSE).
