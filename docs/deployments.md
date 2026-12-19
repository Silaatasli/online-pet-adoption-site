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

After every deployment, run the smoke test below and add a row to the log.

## Before a deployment: back up the database

The API only applies migrations forward (see "Rollback" below), so take a backup before deploying a version with a
new migration:

```bash
docker compose exec -T db pg_dump -U petadoption -d petadoption > backup-<date>.sql
```

To restore it (this replaces the current data). Stop the API first: with the API running, the first request after
the restore failed once because its database connections had been closed.

```bash
docker compose stop api
docker compose exec -T db psql -U petadoption -d postgres -c "DROP DATABASE petadoption WITH (FORCE);" -c "CREATE DATABASE petadoption OWNER petadoption;"
docker compose exec -T db psql -q -U petadoption -d petadoption < backup-<date>.sql
docker compose start api
curl http://localhost:8080/health
```

Checked on 2026-12-19 with the backup of the rehearsal below: 37 applications before, 29 after the restore (the
number in the backup), `Healthy` at the first request.

## Smoke test

Run these after every deployment. Every line must give the expected answer. Replace `<animal-id>`,
`<application-id>` and the email with the values from the earlier answers.

| # | Request | Expected |
|---|---------|----------|
| 1 | `curl http://localhost:8080/health` | `200`, `Healthy` |
| 2 | `curl -o /dev/null -w "%{http_code}" http://localhost:8080/` (applicant page) | `200` |
| 3 | `curl http://localhost:8080/animals` (no role) | `200`, list of available animals |
| 4 | `curl -X POST http://localhost:8080/animals -H "X-Role: Staff" -H "Content-Type: application/json" -d '{"name":"Smoke","species":"Cat","age":2,"gender":"Female","healthStatus":"Healthy"}'` | `201`, note the `id` |
| 5 | Same as 4 without `"age"` | `400` |
| 6 | `curl -X POST http://localhost:8080/applications -H "Content-Type: application/json" -d '{"animalId":"<animal-id>","name":"Smoke Test","phone":"555","email":"smoke1@example.com","address":"1 St","homeType":"House","otherPets":"None","experience":"Some","reason":"Garden"}'` | `201`, note the `id` |
| 7 | Same as 6 with `"email":"smoke2@example.com"` (a second applicant for the same animal) | `201` |
| 8 | `curl "http://localhost:8080/applications/<application-id>/status?email=smoke1@example.com"` | `200` |
| 9 | `curl -X POST http://localhost:8080/applications/<application-id>/review -H "X-Role: Volunteer"` | `403` |
| 10 | `curl -X POST http://localhost:8080/applications/<application-id>/review -H "X-Role: Staff"` | `200` |

Step 7 was added after the rollback rehearsal of 2026-12-19: there, every other step passed while a second applicant
for the same animal got a server error.

## Logs

The API writes its log to the console of its container. Docker keeps it until the container is removed.

```bash
docker compose logs api                 # the whole log of the API
docker compose logs api --since 10m     # only the last 10 minutes
docker compose logs -f api              # follow new lines (Ctrl+C to stop)
docker compose logs db                  # the database log
```

How to read it:

- Each entry starts with the level and the source, for example `info: Microsoft.Hosting.Lifetime[14]`. Look for
  `fail:` first; an error from the database has the PostgreSQL code in it, for example
  `23505: duplicate key value violates unique constraint "IX_Applications_AnimalId_ApplicantEmailKey_Open"`.
- At startup the log shows the migrations step (`No migrations were applied. The database is already up to date.`
  or the names of the migrations applied) and then `Now listening on: http://[::]:8080`.
- Entity Framework logs every SQL command at `info` level (`Executed DbCommand`), so the log is long; filter it, for
  example `docker compose logs api | grep -E "fail:|warn:"`.

## Health check

`GET /health` checks that the API can reach the database (`AddDbContextCheck` in `Program.cs`).

- Database reachable: `200`, `Healthy`.
- Database stopped: `503`, `Unhealthy`, and the log has
  `fail: Microsoft.Extensions.Diagnostics.HealthChecks.DefaultHealthCheckService[103] Health check PetAdoptionDbContext with status Unhealthy`.
  Checked on 2026-12-19: `docker compose stop db` gave `503 Unhealthy`; after `docker compose start db` the API was
  `Healthy` again within 1 second, without a restart.

## Rollback

To go back to an earlier version, deploy its image tag again. The database volume is kept.

```bash
API_IMAGE=ghcr.io/silaatasli/online-pet-adoption-site:sha-<previous commit> docker compose up -d --no-build
curl http://localhost:8080/health
```

Then run the smoke test.

**Data compatibility.** The API applies migrations at startup and only forward: the migrations have `Down` methods,
but the API never runs them. An older version does not undo the newer migrations; it runs on the newer database
schema.

- If no migration was added between the two versions, the rollback is safe (rehearsal step 3 below).
- If the newer version added a migration, the older version may write data that the newer schema does not expect
  (rehearsal step 4 below). Then roll back only together with the backup taken before the deployment, or roll
  forward again and repair the data.
- To see whether migrations were added between two versions:
  `git diff --stat <old commit> <new commit> -- src/PetAdoption.Api/Data/Migrations`

## Log

| Date (UTC) | Version | Environment | Deployed by | Checks | Result |
|---|---|---|---|---|---|
| 2026-12-10 20:15 | `sha-5786457` | Test (Sıla's machine, Docker Desktop) | Sıla | see below | OK |
| 2026-12-19 12:18 | `sha-fe8a4a7` | Test (Sıla's machine, Docker Desktop) | Sıla | Rollback rehearsal step 1 | OK |
| 2026-12-19 12:19 | `sha-cd0d72d` | Test | Sıla | Rehearsal step 2 | OK |
| 2026-12-19 12:19 | `sha-fe8a4a7` | Test | Sıla | Rehearsal step 3: rollback | OK |
| 2026-12-19 12:20 | `sha-1117f82` | Test | Sıla | Rehearsal step 4: rollback across a migration | Smoke OK, second applicant `500` |
| 2026-12-19 12:20 | `sha-cd0d72d` | Test | Sıla | Rehearsal step 5: roll forward and repair | OK |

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

### 2026-12-19, rollback rehearsal (PA-25)

Rehearsal of a deployment, a rollback and a rollback across a migration in the test environment (docker compose on
Sıla's machine, Docker Desktop). The database volume was kept the whole time and already had data from earlier runs
(29 applications). A backup was taken first with `pg_dump`.

| Step | Image tag (commit) | Image digest | CI run that published it |
|------|--------------------|--------------|--------------------------|
| 1, 3 | `sha-fe8a4a7` ([`fe8a4a7`](https://github.com/Silaatasli/online-pet-adoption-site/commit/fe8a4a7de374135c9905fed5308e3795e46b65d3), merge of PR #26, before PA-32) | `sha256:9bf70a885e5f56e2f4825c15fcd3bc67ee0cd79904b94b4d1cd606c5faeaa10f` | [50305225929](https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/50305225929) |
| 2, 5 | `sha-cd0d72d` ([`cd0d72d`](https://github.com/Silaatasli/online-pet-adoption-site/commit/cd0d72dfde653b3db30e9e548dbbaedc3e6a1d68), merge of PR #29, main on 2026-12-19) | `sha256:5000ecf9fac0f4a54a3c7c2ea0266fb5d107ef14e74e1888efcf652a0d66214d` | [50373129856](https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/50373129856) |
| 4 | `sha-1117f82` ([`1117f82`](https://github.com/Silaatasli/online-pet-adoption-site/commit/1117f82f4cc1439059ae43120f8ddf5f558e4b3f), merge of PR #25, before the PA-19 migration) | `sha256:3be1f0b6e23af4b4fe4a2740327fc5abae1a26e26cb1ff46867ee7702d954565` | [50077228142](https://github.com/Silaatasli/online-pet-adoption-site/actions/runs/50077228142) |

Between `sha-fe8a4a7` and `sha-cd0d72d` there is no new migration; the visible difference is PA-32
(`GET /applications/{id}` for staff). Between `sha-1117f82` and the others there is one migration,
`EnforceOneOpenApplicationPerApplicant` (PA-19: new column `ApplicantEmailKey` and a unique index).

1. **12:18 deploy `sha-fe8a4a7`.** `Healthy` 2 s after start. Smoke test: all steps passed.
   `GET /applications/{id}` as Staff: `404` (the endpoint does not exist in this version).
2. **12:19 deploy `sha-cd0d72d`.** `Healthy` after 2 s. Smoke test: all steps passed. `GET /applications/{id}` as
   Staff: `200`, also for the application created in step 1.
3. **12:19 rollback to `sha-fe8a4a7`.** The image was already on the machine, so the rollback took 11 s from the
   command to `Healthy`. Smoke test: all steps passed. `GET /applications/{id}`: `404` again, so the old version
   really runs. Data written by `sha-cd0d72d` can be read by the old version (`GET /applications/{id}/history` →
   `200`).
4. **12:20 rollback across a migration to `sha-1117f82`.** `Healthy` after 3 s and the smoke test as it was then
   (without step 7) passed. But a second applicant for the same animal got `500`. Log:
   `23505: duplicate key value violates unique constraint "IX_Applications_AnimalId_ApplicantEmailKey_Open"`.
   Cause: the old version does not know the column `ApplicantEmailKey`, so the database fills in its default `''`
   for every new application; two open applications for the same animal then have the same key `''`, and the unique
   index refuses the second one. 2 applications were saved with an empty key.
5. **12:20 roll forward to `sha-cd0d72d` and repair.** The empty keys were filled with the same SQL as the migration:
   `UPDATE "Applications" SET "ApplicantEmailKey" = lower(trim("ApplicantEmail")) WHERE "ApplicantEmailKey" = '';`
   (2 rows). Afterwards no application has an empty key, the smoke test passed, and two applicants for the same
   animal both got `201`.
6. **12:20 health check without the database.** `docker compose stop db`: `/health` → `503 Unhealthy`.
   `docker compose start db`: `Healthy` again after 1 s.

What we learned:

- A rollback to a version with the same migrations is quick and safe: deploy the earlier tag, check `/health`, run
  the smoke test.
- A rollback across a migration can look fine (health and smoke test passed) and still break a rule. Before a
  rollback, check for migrations between the two versions; if there are any, restore the backup or roll forward.
- The smoke test did not show the problem in step 4, so step 7 (a second applicant for the same animal) was added.
