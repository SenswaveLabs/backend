## Temporary place for VPS configuration informations

### Production deployment (VPS, no registry)

Production deploy is handled by GitHub Actions workflows:
- `.github/workflows/prod-deploy.yml` deploys **API only** on `release: published` (and optionally manual `workflow_dispatch`).
- `.github/workflows/prod-worker-deploy.yml` deploys **Worker only** (manual) and requires `release_tag`.

Because the production VPS has **no Docker registry**, the self-hosted runner exports the built image as `tar.gz`, uploads it via SSH, and the VPS loads it with `docker load`.

#### Required VPS contract

On the VPS there must be a folder:
- `/opt/senswave-api`

And inside it a `docker-compose.yml` that supports updating only specific services and uses `IMAGE_TAG`:

```yaml
version: "3.8"

services:
  senswave.api:
    image: senswave-api:${IMAGE_TAG:-latest}
    container_name: Senswave.Api.Production
    restart: unless-stopped

  senswave.datasource.worker:
    image: senswave-data-source-worker:${IMAGE_TAG:-latest}
    container_name: Senswave.DataSource.Worker.Production
    restart: unless-stopped
```

The workflows expect these service names so they can run:
- `IMAGE_TAG=<release_tag> docker compose up -d --no-deps senswave.api`
- `IMAGE_TAG=<release_tag> docker compose up -d --no-deps senswave.datasource.worker`

#### GitHub Actions secrets

Required secrets:
- `VPS_HOST`
- `VPS_USER`
- `VPS_SSH_PORT` (optional; defaults to 22)

Required variables:
- `VPS_SSH_KEY_PATH` (absolute path to the SSH private key on the self-hosted runner)

Self-hosted runner must already have SSH access configured to the VPS (key exists at `VPS_SSH_KEY_PATH` and permissions allow using it).