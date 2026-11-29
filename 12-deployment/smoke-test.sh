#!/usr/bin/env bash
# Builds the image, starts it together with its database and checks that it really
# starts up and serves requests. Works on Linux, macOS (also its old bash 3.2) and
# Git Bash on Windows. Used by CI; run it locally with: ./smoke-test.sh
set -euo pipefail
cd "$(dirname "$0")"

port="${API_PORT:-8080}"
export API_PORT="$port"

# #region smoke
cleanup() {
    # Show what the API logged when something went wrong, then remove everything
    if [ "$1" != 0 ]; then docker compose logs api; fi
    docker compose down -v
}
trap 'cleanup $?' EXIT

# --wait-timeout: give up if the containers never become healthy
docker compose up --build --detach --wait --wait-timeout 120

# Running is not the same as ready: wait for the readiness check
for attempt in $(seq 1 30); do
    if curl --fail --silent "http://localhost:$port/health/ready" > /dev/null; then
        break
    fi
    if [ "$attempt" = 30 ]; then
        echo "The API did not become ready in 30 seconds" >&2
        exit 1
    fi
    sleep 1
done

# One real request, which goes through the database
curl --fail --silent --show-error "http://localhost:$port/api/games/new"
echo
echo "Smoke test passed"
# #endregion smoke
