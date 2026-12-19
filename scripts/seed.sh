#!/bin/sh
# Loads test data through the API: 6 animals and 1 application.
# Run it with Docker: docker compose --profile seed run --rm seed
# Or directly if curl is installed: sh scripts/seed.sh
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

add_animal() {
  curl -fs -X POST "$API_URL/animals" -H "X-Role: Staff" -H "Content-Type: application/json" -d "$1" \
    | sed -n 's/.*"id":"\([^"]*\)".*/\1/p'
}

luna=$(add_animal '{"name":"Luna","species":"Cat","age":2,"gender":"Female","healthStatus":"Healthy","breed":"Tabby","size":"Small","vaccinationInfo":"Rabies, FVRCP","description":"Calm, likes quiet homes"}')
add_animal '{"name":"Max","species":"Dog","age":4,"gender":"Male","healthStatus":"Healthy","breed":"Golden Retriever","size":"Large","vaccinationInfo":"Rabies, DHPP","description":"Friendly, good with children"}' > /dev/null
add_animal '{"name":"Pamuk","species":"Cat","age":1,"gender":"Female","healthStatus":"Healthy","size":"Small","description":"Playful kitten"}' > /dev/null
add_animal '{"name":"Karabas","species":"Dog","age":6,"gender":"Male","healthStatus":"Needs daily medicine","breed":"Kangal mix","size":"Large","description":"Needs a house with a garden"}' > /dev/null
add_animal '{"name":"Boncuk","species":"Rabbit","age":3,"gender":"Female","healthStatus":"Healthy","size":"Small"}' > /dev/null
add_animal '{"name":"Duman","species":"Cat","age":8,"gender":"Male","healthStatus":"Healthy","vaccinationInfo":"Rabies","description":"Older cat, very gentle"}' > /dev/null

application=$(curl -fs -X POST "$API_URL/applications" -H "X-Role: Applicant" -H "Content-Type: application/json" \
  -d "{\"animalId\":\"$luna\",\"name\":\"Test Applicant\",\"phone\":\"555-0100\",\"email\":\"test@example.com\",\"address\":\"1 Test Street\",\"homeType\":\"Apartment\",\"otherPets\":\"None\",\"experience\":\"Had a cat before\",\"reason\":\"Wants a calm cat\"}" \
  | sed -n 's/.*"id":"\([^"]*\)".*/\1/p')

echo "Done: 6 animals and 1 application were added."
echo "To see the application, open http://localhost:8080/status.html and enter"
echo "  application number: $application"
echo "  email: test@example.com"
