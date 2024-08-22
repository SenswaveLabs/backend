## Running Docker For Development

### Env Templates

- ```.env.template``` - developmnet env over http
- ```.env.template.https``` - production env over https

### HTTP

- Create ```.env``` file.
- Copy contents of ```.env.template``` to ```.env``` 
- Run: ```docker compose up -d```

### HTTPS

First step is to prepare certificates (this have to be made only once):
- run ```dotnet dev-certs https -ep .\https\senswave.api.pfx -p password```
- run ```dotnet dev-certs https --trust```
(certificates should be generated in docker folder)


Second step is running application:
- change port ```8080``` to port ```8081``` (https port)
- Create ```.env``` file.
- Copy contents of ```.env.template.https``` to ```.env``` 
- Run: ```docker compose up -d```

#### Clarification

In first https command we can easilly change password however we will have to update approperate env variable: ```ASPNETCORE_Kestrel__Certificates__Default__Password```.

## Important Envs

- ```ASPNETCORE_ENVIRONMENT=Development|Production``` - This env disables swagger and switches application to be more like production mode.
- ```BUILD_CONFIGURATION=Debug|Release``` - Compiles code to be using dll that we will be able to debug / or not.