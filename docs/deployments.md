# Deployments

Each deployment runs a published container image from GitHub Packages with `docker compose`.

- Image: `ghcr.io/silaatasli/online-pet-adoption-site`, tagged `sha-<commit>` for every merge to `main`.
- Test environment: a team member's machine with Docker Desktop. The image is pulled without logging in.

How to deploy a version:

```bash
docker pull ghcr.io/silaatasli/online-pet-adoption-site:sha-<commit>
API_IMAGE=ghcr.io/silaatasli/online-pet-adoption-site:sha-<commit> docker compose up -d --no-build
curl http://localhost:8080/health
```

## Log

| Date (UTC) | Version | Environment | Deployed by | Checks | Result |
|---|---|---|---|---|---|
| 2026-12-10 20:15 | `sha-5786457` | Test (Sıla's machine, Docker Desktop) | Sıla | see below | OK |

### 2026-12-10, `sha-5786457`

- Commit: [`5786457`](https://github.com/Silaatasli/online-pet-adoption-site/commit/5786457b50be9f728f6e9db5271c2997d19bd682) (merge of PR #8, includes PA-6 and PA-8)
- CI run that published the image: https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/48636695426
- Image digest: `sha256:0890eb99891292bf7c91e0d62658086ab6a8da4c1acc733b8a97943c052e54ef`
- Checks:
  - `docker compose up -d --no-build` with `API_IMAGE` set: the API started after the database health check passed.
  - `GET /health` → `Healthy`.
  - `POST /animals` as Staff with all required fields → `201 Created`.
  - `POST /animals` without an age → `400 Bad Request`.
  - `GET /animals` without a role → lists the available animals, including data from earlier runs (the database
    volume was kept).
