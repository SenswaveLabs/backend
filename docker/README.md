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

## Move a local database from PostgreSQL 17 to 18

PostgreSQL 18 does not open the data of version 17, so `senswave.database` stops with the error `there appears to be PostgreSQL data in: /var/lib/postgresql`. If you do not need the data, run `docker compose down --volumes` and start the environment again.

To keep the data, run these commands in `docker`. Before you update the repository:

```
docker compose stop senswave.api senswave.datasource.worker
docker compose exec senswave.database sh -c 'pg_dump -U "$POSTGRES_USER" -f /tmp/senswave.sql "$POSTGRES_DB"'
docker compose cp senswave.database:/tmp/senswave.sql ./senswave.sql
```

Check that the end of `senswave.sql` says `PostgreSQL database dump complete`. **The next command deletes the old database**, and all other volumes of the environment:

```
docker compose down --volumes
```

After you update the repository, load the data before the API starts:

```
docker compose up -d --wait senswave.database
docker compose cp ./senswave.sql senswave.database:/tmp/senswave.sql
docker compose exec senswave.database sh -c 'psql -q -v ON_ERROR_STOP=1 -U "$POSTGRES_USER" -d "$POSTGRES_DB" -f /tmp/senswave.sql'
docker compose up -d --build
```

Then delete `senswave.sql`. It holds the data of the accounts.

## MQTT broker

The environment has a Mosquitto broker. Inside the Compose network its host is `mqtt` (port 1883). From your machine use `localhost:7007` (set by `MQTT_PORT`). The user file in `mosquitto/pwfile` holds only test credentials, and the broker also accepts anonymous clients. The same broker also answers to the second name `mqtt-upgrade`, because the API allows one broker for each address and the upgrade test keeps its own broker while the other environment tests run.

## Run the published version

To run the images that the main branch published, instead of building from the working tree, add the override file:

`docker compose -f docker-compose.yml -f docker-compose.latest.yml up -d`

To run a release instead, set the tag: `SENSWAVE_BASE_TAG=v1.1.2` before the command (PowerShell: `$env:SENSWAVE_BASE_TAG = "v1.1.2"`).
