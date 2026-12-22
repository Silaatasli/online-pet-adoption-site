#!/bin/sh
# Loads the test data for the NFR measurements (PA-23) through the API: 60 animals and 30 applications.
# Run it on an empty database (see "Reset to empty" in the README):
#   docker compose --profile seed run --rm --entrypoint sh seed /scripts/seed-nfr.sh
set -e

API_URL="${API_URL:-http://localhost:8080}"

echo "Waiting for the API at $API_URL ..."
i=0
until curl -fs "$API_URL/health" > /dev/null; do
  i=$((i + 1))
  if [ "$i" -ge 30 ]; then
    echo "The API did not answer. Start it first with: docker compose up -d"
    exit 1
  fi
  sleep 2
done

n=1
while [ "$n" -le 60 ]; do
  case $((n % 3)) in
    0) species=Rabbit ;;
    1) species=Cat ;;
    2) species=Dog ;;
  esac
  animal=$(curl -fs -X POST "$API_URL/animals" -H "X-Role: Staff" -H "Content-Type: application/json" \
    -d "{\"name\":\"Animal $n\",\"species\":\"$species\",\"age\":$((n % 12 + 1)),\"gender\":\"Female\",\"healthStatus\":\"Healthy\",\"description\":\"Test animal $n for the measurements\"}" \
    | sed -n 's/.*"id":"\([^"]*\)".*/\1/p')

  # The first 30 animals get one application each.
  if [ "$n" -le 30 ]; then
    application=$(curl -fs -X POST "$API_URL/applications" -H "X-Role: Applicant" -H "Content-Type: application/json" \
      -d "{\"animalId\":\"$animal\",\"name\":\"Test Applicant $n\",\"phone\":\"555-0100\",\"email\":\"test$n@example.com\",\"address\":\"$n Test Street\",\"homeType\":\"Apartment\",\"otherPets\":\"None\",\"experience\":\"Had a pet before\",\"reason\":\"Test application $n\"}" \
      | sed -n 's/.*"id":"\([^"]*\)".*/\1/p')
    if [ "$n" -eq 1 ]; then
      first_animal=$animal
      first_application=$application
    fi
  fi
  n=$((n + 1))
done

echo "Animals in the list: $(curl -fs "$API_URL/animals" | grep -o '"id"' | wc -l | tr -d ' ')"
echo "Pages to measure:"
echo "  http://localhost:8080/"
echo "  http://localhost:8080/apply.html?animal=$first_animal&name=Animal%201"
echo "  http://localhost:8080/status.html?id=$first_application&email=test1@example.com"
