#!/usr/bin/env bash
# Builds the solution and runs the three xunit.v3 test executables (never `dotnet test`,
# which these Microsoft.Testing.Platform projects reject). Prints one summary line per
# test project and the details of what failed; a run with no summary or 0 tests fails.
#
# Usage: scripts/verify.sh [Debug|Release]      (from any directory; default Debug)
# Exit code: 0 green, 1 build or test failure, 2 bad usage.

set -uo pipefail

CONFIGURATION="${1:-Debug}"
case "$CONFIGURATION" in
  Debug | Release) ;;
  *) echo "Usage: scripts/verify.sh [Debug|Release]" >&2; exit 2 ;;
esac

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
SOLUTION="$ROOT/Aurora Flowboard.slnx"
TEST_PROJECTS=(
  Aurora.Flowboard.Domain.UnitTests
  Aurora.Flowboard.Application.UnitTests
  Aurora.Flowboard.ArchitectureTests
)
MAX_LINES_PER_FAILURE=25

LOG_DIR="$(mktemp -d)"
trap 'rm -rf "$LOG_DIR"' EXIT

build_log="$LOG_DIR/build.log"
if ! dotnet build "$SOLUTION" -c "$CONFIGURATION" -nologo -tl:off -v q >"$build_log" 2>&1; then
  echo "❌ Build failed ($CONFIGURATION)"
  # Warnings are errors in this repo, so both matter. Each one is printed once.
  grep -E ': (error|warning) [A-Z]+[0-9]+' "$build_log" | sed -E 's/ \[[^]]+\]$//' | sort -u
  if grep -qE 'MSB302[17]' "$build_log"; then
    echo "A file is locked: stop the running API (Visual Studio or dotnet run) and run again."
  fi
  exit 1
fi
echo "✅ Build clean ($CONFIGURATION)"

status=0
for project in "${TEST_PROJECTS[@]}"; do
  exe="$ROOT/test/$project/bin/$CONFIGURATION/net10.0/$project"
  [ -f "$exe.exe" ] && exe="$exe.exe"
  log="$LOG_DIR/$project.log"

  "$exe" -noColor >"$log" 2>&1
  exit_code=$?

  summary="$(grep -E "^[[:space:]]*$project[[:space:]]+Total:" "$log" | tail -1 | sed -E 's/^[[:space:]]+//')"
  if [ -z "$summary" ]; then
    echo "❌ $project: no test summary (exit code $exit_code). Last lines of its output:"
    tail -20 "$log"
    status=1
    continue
  fi

  total="$(sed -E 's/.*Total: ([0-9]+).*/\1/' <<<"$summary")"
  failed="$(sed -E 's/.*Failed: ([0-9]+).*/\1/' <<<"$summary")"
  errors="$(sed -E 's/.*Errors: ([0-9]+).*/\1/' <<<"$summary")"

  if [ "$exit_code" -eq 0 ] && [ "$total" -gt 0 ] && [ "$failed" -eq 0 ] && [ "$errors" -eq 0 ]; then
    echo "✅ $summary"
    continue
  fi

  status=1
  echo "❌ $summary (exit code $exit_code)"
  [ "$total" -eq 0 ] && echo "   No test ran: check the test filter or the build output."
  # Each failure: its [FAIL] line and the indented message and stack lines below it.
  awk -v max="$MAX_LINES_PER_FAILURE" '
    /\[FAIL\]/ { print; left = max; next }
    left > 0 && /^[[:space:]]{6,}/ { print; left--; next }
    { left = 0 }
  ' "$log"
done

exit "$status"
