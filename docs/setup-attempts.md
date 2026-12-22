# Independent setup attempt (PA-26)

Someone who is not a developer on this project set up the system using only the README in `main` ("First time
setup", then "Load test data", then "Reset to empty"). The README steps were added in
[PR #32](https://github.com/Silaatasli/online-pet-adoption-site/pull/32).

- Who: student, not a developer on this project
- Date: 2026-12-21, 19:25 to 19:40
- Computer: MacBook Air (Apple silicon), macOS 15.7.3
- Docker Desktop: already installed (installed earlier the same day)

| Step | Worked? | What happened |
|---|---|---|
| 1. Start Docker Desktop | yes | No problems |
| 2. `git clone` and `cd` | yes | No problems |
| 3. `docker compose up -d --build` | yes | No problems |
| 4. `/health` shows `Healthy` | yes | No problems |
| 5. Site opens on localhost:8080 | yes | No problems |
| Load test data | yes | No problems |
| Status page with the printed number and email | yes | No problems |
| Reset to empty | yes | No problems |

Anything unclear in the README: nothing.

Problems found: none, so no change to the README or the scripts was needed.
