#!/usr/bin/env bash
# Starts the API with its database and the monitoring stack, and checks that the monitoring
# works: telemetry arrives, Grafana is provisioned, and the alert fires when the database
# goes down. Works on Linux, macOS and Git Bash on Windows. Used by CI; run it locally with:
#   ./smoke-test.sh
set -euo pipefail
cd "$(dirname "$0")"

port="${API_PORT:-8080}"
export API_PORT="$port"
api="http://localhost:$port"
prometheus="http://localhost:9090"
grafana="http://localhost:3000"

cleanup() {
    if [ "$1" != 0 ]; then docker compose logs api otel-collector; fi
    docker compose down -v
}
trap 'cleanup $?' EXIT

# #region eventually
# Telemetry is sent in batches, every few seconds: a check is retried until it passes
eventually() {
    local description="$1" timeout="$2"
    shift 2
    for _ in $(seq 1 "$timeout"); do
        if "$@" > /dev/null 2>&1; then
            echo "ok: $description"
            return 0
        fi
        sleep 1
    done
    echo "FAILED after ${timeout}s: $description" >&2
    return 1
}
# #endregion eventually

# #region checks
ready() { curl -sf "$api/health/ready"; }

metrics_arrive() {
    curl -sf -G "$prometheus/api/v1/query" \
        --data-urlencode 'query=wordgame_games_started_total{service_name="wordgame-api"}' | grep -q '"value"'
}

# Loki and Tempo are queried through Grafana: this also checks its data sources
logs_arrive() {
    curl -sf -G "$grafana/api/datasources/proxy/uid/loki/loki/api/v1/query_range" \
        --data-urlencode 'query={service_name="wordgame-api"} |= "Started a game"' | grep -q '"values"'
}

traces_arrive() {
    curl -sf -G "$grafana/api/datasources/proxy/uid/tempo/api/search" \
        --data-urlencode 'q={resource.service.name="wordgame-api" && name="GET /api/games/new"}' | grep -q '"traceID"'
}

dashboard_provisioned() { curl -sf "$grafana/api/dashboards/uid/wordgame-api"; }

alert_firing() {
    curl -sf "$prometheus/api/v1/alerts" | grep -q '"alertname":"HighErrorRate".*"state":"firing"'
}
# #endregion checks

docker compose up --build --detach --wait --wait-timeout 180

# #region smoke
eventually "the API is ready" 30 ready
eventually "metrics arrive in Prometheus" 60 metrics_arrive
eventually "logs arrive in Loki" 60 logs_arrive
eventually "traces arrive in Tempo" 60 traces_arrive
eventually "the dashboard is provisioned" 30 dashboard_provisioned

# An alert that has never fired is not known to work: break what it watches
docker compose stop db
eventually "the error rate alert fires" 150 alert_firing

docker compose start db
eventually "the API is ready again" 60 ready
# #endregion smoke
echo "Smoke test passed"
