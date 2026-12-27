# Running Docker

## Environment vairables

Required environments are in `.env.template` files, in order to run docker compose you need to create `.env` file basing on template.

Current Evironments sets:
- `api` - Environments variables for api
- `smtp` - Environment variables used in smtp server
- `database` - Environment variables used in database
- `messagebus` - Environment variables used in message bus
- `seed` - Environment variables for seeding

### Https with Environment Variables

First step is to prepare certificates (this have to be made only once), example:
- run ```dotnet dev-certs https -ep .\https\senswave.api.pfx -p password``` (run command in `docker` folder)
- run ```dotnet dev-certs https --trust```

Second step is adding proper environment variables in `api.env.template`:
- set `ASPNETCORE_HTTPS_PORTS`
- set `ASPNETCORE_Kestrel__Certificates__Default__Password`
- set `ASPNETCORE_Kestrel__Certificates__Default__Path`

Third step adjust other environments like `Seed__Instance`.

Now you can start docker compose

## Run Environment

You can adjust ports in docker-compose on in .env.
Command: `docker-compose up -d`.

The statistics worker, which fills the database gauges of the metrics, is not started by default. Start it with `docker compose --profile statistics up -d`.


## MQTT broker

The environment has a Mosquitto broker. Inside the Compose network its host is `mqtt` (port 1883). From your machine use `localhost:7007` (set by `MQTT_PORT`). The user file in `mosquitto/pwfile` holds only test credentials, and the broker also accepts anonymous clients. The same broker also answers to the second name `mqtt-upgrade`, because the API allows one broker for each address and the upgrade test keeps its own broker while the other environment tests run.

This broker has a private address, so `.env.template` sets `Modules__DataSource__Brokers__AllowPrivateAddresses=true` for the API and the worker. An `.env` file made from an older template needs this line too. Never set it in production.

## Run the published version

To run the images that the main branch published, instead of building from the working tree, add the override file:

`docker compose -f docker-compose.yml -f docker-compose.latest.yml up -d`

To run a release instead, set the tag: `SENSWAVE_BASE_TAG=v1.1.2` before the command (PowerShell: `$env:SENSWAVE_BASE_TAG = "v1.1.2"`).
